using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Central scene UI controller for Isaac-style Pickup Banners, 3-Card Hymn Drafts,
    /// Floor 2+ Shop Forge, Pause/Stats overlay (Esc), Character Select, and Run Summary.
    /// </summary>
    public class CosmicModalUIController : MonoBehaviour
    {
        public static CosmicModalUIController Instance { get; private set; }

        [Header("Item Pickup Banner (Isaac-Style)")]
        public GameObject pickupBannerRoot;
        public TextMeshProUGUI pickupTitleText;
        public TextMeshProUGUI pickupSubtitleText;
        public float bannerDuration = 2.4f;

        [Header("Hymn Draft Modal")]
        public GameObject draftPanel;
        public Transform draftCardContainer;
        public GameObject draftCardPrefab;

        [Header("Shop Forge Modal")]
        public GameObject forgePanel;
        public Transform forgeCardContainer;
        public GameObject forgeSlotPrefab;
        public TextMeshProUGUI forgeDustText;
        public Button forgeCloseButton;

        [Header("Pause / Stats Modal (Esc)")]
        public GameObject pausePanel;
        public TextMeshProUGUI pauseStatsText;
        public TextMeshProUGUI pauseCodexText;
        public Button pauseResumeButton;
        public Button pauseRestartButton;
        public Button pauseCharSelectButton;
        public Button pausePillarHubButton;

        [Header("Character Select Modal")]
        public GameObject characterSelectPanel;
        public Transform characterListContainer;
        public GameObject characterButtonPrefab;
        public TMP_InputField characterSeedInput;

        [Header("Pillar Hub Starlight Upgrades")]
        public GameObject pillarHubPanel;
        public TextMeshProUGUI hubStarlightText;
        public TextMeshProUGUI hubSecretsText;
        public Transform hubUpgradeContainer;
        public GameObject hubUpgradeButtonPrefab;
        public Button hubCloseButton;

        [Header("Run Summary Modal (Death / Victory)")]
        public GameObject runSummaryPanel;
        public TextMeshProUGUI summaryTitleText;
        public TextMeshProUGUI summaryBodyText;
        public Button summaryRestartButton;
        public Button summaryCharSelectButton;
        public Button summaryPillarHubButton;
        public Button summaryVictoryLapButton;

        [Header("Controls & Field Guide Modal (F1)")]
        public GameObject guidePanel;
        public TextMeshProUGUI guideBodyText;
        public Button guideCloseButton;

        private float _bannerTimer;
        private bool _isPaused;
        private Action<HymnAttackData> _onDraftSelected;
        private readonly Queue<(string title, string subtitle)> _bannerQueue = new Queue<(string, string)>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (pickupBannerRoot != null) pickupBannerRoot.SetActive(false);
            if (draftPanel != null) draftPanel.SetActive(false);
            if (forgePanel != null) forgePanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (pillarHubPanel != null) pillarHubPanel.SetActive(false);
            if (runSummaryPanel != null) runSummaryPanel.SetActive(false);
            if (guidePanel != null) guidePanel.SetActive(false);

            if (guideCloseButton != null) guideCloseButton.onClick.AddListener(ToggleGuide);

            if (forgeCloseButton != null) forgeCloseButton.onClick.AddListener(CloseShopForge);
            if (hubCloseButton != null) hubCloseButton.onClick.AddListener(ClosePillarHub);
            if (pauseResumeButton != null) pauseResumeButton.onClick.AddListener(TogglePause);
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(() =>
            {
                ClosePause();
                CosmicRunManager.Instance?.StartNewRun();
            });
            if (pauseCharSelectButton != null) pauseCharSelectButton.onClick.AddListener(() =>
            {
                ClosePause();
                OpenCharacterSelect();
            });
            if (pausePillarHubButton != null) pausePillarHubButton.onClick.AddListener(() =>
            {
                ClosePause();
                OpenPillarHub();
            });
            if (summaryRestartButton != null) summaryRestartButton.onClick.AddListener(() =>
            {
                if (runSummaryPanel != null) runSummaryPanel.SetActive(false);
                CosmicRunManager.Instance?.StartNewRun();
            });
            if (summaryCharSelectButton != null) summaryCharSelectButton.onClick.AddListener(() =>
            {
                if (runSummaryPanel != null) runSummaryPanel.SetActive(false);
                OpenCharacterSelect();
            });
            if (summaryPillarHubButton != null) summaryPillarHubButton.onClick.AddListener(() =>
            {
                if (runSummaryPanel != null) runSummaryPanel.SetActive(false);
                OpenPillarHub();
            });
            if (summaryVictoryLapButton != null) summaryVictoryLapButton.onClick.AddListener(() =>
            {
                if (runSummaryPanel != null) runSummaryPanel.SetActive(false);
                CosmicRunManager.Instance?.StartVictoryLap();
            });
        }

        private void Update()
        {
            if (_bannerTimer > 0f)
            {
                _bannerTimer -= Time.unscaledDeltaTime;
                if (_bannerTimer <= 0f)
                {
                    if (_bannerQueue.Count > 0)
                    {
                        var next = _bannerQueue.Dequeue();
                        DisplayBannerImmediate(next.title, next.subtitle);
                    }
                    else if (pickupBannerRoot != null)
                    {
                        pickupBannerRoot.SetActive(false);
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.F1))
            {
                ToggleGuide();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (guidePanel != null && guidePanel.activeSelf)
                {
                    ToggleGuide();
                    return;
                }

                bool blockingModal = (draftPanel != null && draftPanel.activeSelf)
                    || (forgePanel != null && forgePanel.activeSelf)
                    || (characterSelectPanel != null && characterSelectPanel.activeSelf)
                    || (pillarHubPanel != null && pillarHubPanel.activeSelf)
                    || (runSummaryPanel != null && runSummaryPanel.activeSelf);

                if (!blockingModal)
                {
                    TogglePause();
                }
            }
        }

        public void ShowPickupBanner(string title, string subtitle = "")
        {
            if (pickupBannerRoot == null) return;

            if (_bannerTimer > 0f)
            {
                if (_bannerQueue.Count < 4) _bannerQueue.Enqueue((title, subtitle));
                return;
            }

            DisplayBannerImmediate(title, subtitle);
        }

        private void DisplayBannerImmediate(string title, string subtitle)
        {
            if (pickupTitleText != null) pickupTitleText.text = title.ToUpperInvariant();
            if (pickupSubtitleText != null) pickupSubtitleText.text = subtitle;

            pickupBannerRoot.SetActive(true);
            _bannerTimer = bannerDuration;
        }

        public bool OpenHymnDraft(List<HymnAttackData> choices, Action<HymnAttackData> onSelect)
        {
            if (draftPanel == null || draftCardContainer == null || draftCardPrefab == null) return false;
            if (choices == null || choices.Count == 0) return false;

            _onDraftSelected = onSelect;

            foreach (Transform child in draftCardContainer)
            {
                Destroy(child.gameObject);
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            HymnDeckController playerDeck = player != null ? player.GetComponent<HymnDeckController>() : null;

            foreach (HymnAttackData hymn in choices)
            {
                HymnAttackData choice = hymn;
                GameObject cardObj = Instantiate(draftCardPrefab, draftCardContainer);
                bool canAscend = playerDeck != null && choice.upgradedVersion != null && playerDeck.FindSlotIndex(choice) >= 0;

                Image art = cardObj.transform.Find("CardArt")?.GetComponent<Image>();
                if (art != null && choice.cardArt != null) art.sprite = choice.cardArt;

                TextMeshProUGUI title = cardObj.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
                if (title != null)
                {
                    title.text = canAscend ? $"{choice.hymnName} [ASCEND]" : choice.hymnName;
                }

                TextMeshProUGUI stats = cardObj.transform.Find("MultiplierText")?.GetComponent<TextMeshProUGUI>();
                if (stats != null)
                {
                    string chargeInfo = choice.maxCharges > 0 ? $" | {choice.maxCharges} Charges" : " | Uncharged";
                    stats.text = $"Power: x{choice.powerMultiplier:F1}{chargeInfo}";
                }

                TextMeshProUGUI devotionText = cardObj.transform.Find("DevotionText")?.GetComponent<TextMeshProUGUI>();
                if (devotionText != null)
                {
                    devotionText.text = (choice.devotionGrants != null && choice.devotionGrants.Count > 0)
                        ? string.Join(", ", choice.devotionGrants.Select(g => $"+{g.amount} {g.god}"))
                        : "No Devotion";
                }

                Button selectBtn = cardObj.transform.Find("SelectButton")?.GetComponent<Button>();
                if (selectBtn != null)
                {
                    selectBtn.onClick.AddListener(() =>
                    {
                        draftPanel.SetActive(false);
                        Time.timeScale = 1f;
                        _onDraftSelected?.Invoke(choice);
                    });
                }
            }

            draftPanel.SetActive(true);
            Time.timeScale = 0f;
            return true;
        }

        public bool OpenShopForge(
            HymnDeckController deck,
            RunCurrencyWallet wallet,
            int upgradeCost,
            int purgeCost,
            Action onServiceCompleted)
        {
            if (forgePanel == null || forgeCardContainer == null || forgeSlotPrefab == null) return false;
            if (deck == null || wallet == null) return false;

            if (forgeDustText != null) forgeDustText.text = $"Cosmic Dust: {wallet.cosmicDust}";

            foreach (Transform child in forgeCardContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < deck.equippedHymns.Count; i++)
            {
                int slotIndex = i;
                HymnAttackData hymn = deck.equippedHymns[slotIndex].data;
                if (hymn == null) continue;

                GameObject slotObj = Instantiate(forgeSlotPrefab, forgeCardContainer);

                TextMeshProUGUI titleText = slotObj.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
                if (titleText != null) titleText.text = $"{hymn.hymnName} (x{hymn.powerMultiplier:F1})";

                Button upgradeBtn = slotObj.transform.Find("UpgradeButton")?.GetComponent<Button>();
                if (upgradeBtn != null)
                {
                    upgradeBtn.interactable = hymn.upgradedVersion != null && wallet.cosmicDust >= upgradeCost;
                    upgradeBtn.onClick.AddListener(() =>
                    {
                        if (wallet.TrySpendDust(upgradeCost) && deck.UpgradeHymn(slotIndex))
                        {
                            onServiceCompleted?.Invoke();
                            CloseShopForge();
                        }
                    });
                }

                Button purgeBtn = slotObj.transform.Find("PurgeButton")?.GetComponent<Button>();
                if (purgeBtn != null)
                {
                    purgeBtn.interactable = deck.equippedHymns.Count > 1 && wallet.cosmicDust >= purgeCost;
                    purgeBtn.onClick.AddListener(() =>
                    {
                        if (wallet.TrySpendDust(purgeCost) && deck.RemoveHymn(slotIndex))
                        {
                            onServiceCompleted?.Invoke();
                            CloseShopForge();
                        }
                    });
                }
            }

            forgePanel.SetActive(true);
            Time.timeScale = 0f;
            return true;
        }

        public void CloseShopForge()
        {
            if (forgePanel != null) forgePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        public void TogglePause()
        {
            if (pausePanel == null) return;

            _isPaused = !_isPaused;
            pausePanel.SetActive(_isPaused);
            Time.timeScale = _isPaused ? 0f : 1f;

            if (_isPaused) RefreshPauseStats();
        }

        public void ToggleGuide()
        {
            if (guidePanel == null) return;
            bool next = !guidePanel.activeSelf;
            guidePanel.SetActive(next);
            Time.timeScale = next ? 0f : (_isPaused ? 0f : 1f);
        }

        public void ClosePause()
        {
            _isPaused = false;
            if (pausePanel != null) pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        private void RefreshPauseStats()
        {
            if (pauseStatsText == null) return;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            SiblingStats stats = player != null ? player.GetComponent<SiblingStats>() : null;
            CosmicRunManager mgr = CosmicRunManager.Instance;

            if (stats == null)
            {
                pauseStatsText.text = "PAUSED";
                return;
            }

            string floorInfo = mgr != null && mgr.floorGenerator != null
                ? $"Floor {mgr.currentFloor} ({mgr.floorGenerator.activeGodTheme}) | Seed: COSM-{mgr.floorGenerator.ActiveRunSeed}\nTime: {mgr.GetFormattedRunTime()} | Rooms: {mgr.roomsCleared} | Slain: {mgr.enemiesDefeated}"
                : "Floor 1";

            string crownTag = stats.IsCrownActive ? " [CROWN 1.65x]" : string.Empty;
            string babylonTag = stats.IsBabylonRageActive ? " [CRACKED SUN]" : string.Empty;
            string statsSummary =
                $"{floorInfo}\n\n" +
                $"Power: {stats.Power:F1}{crownTag}{babylonTag}\n" +
                $"Cadence: {stats.Cadence:F2}x\n" +
                $"Velocity: {stats.Velocity:F1}\n" +
                $"Reach: {stats.Reach:F1}\n" +
                $"Move Speed: {stats.MoveSpeed:F1}\n" +
                $"Agility: {stats.Agility:F2}\n" +
                $"Fortune: {stats.Fortune:F1}\n" +
                $"Bonus Charges: +{stats.BonusCharges}\n" +
                $"Split Gen: {stats.SplitGenerations} ({1 << stats.SplitGenerations}x)";

            string codexSummary = BuildCodexSummary(player);

            if (pauseCodexText != null)
            {
                pauseStatsText.text = statsSummary;
                pauseCodexText.text = codexSummary;
            }
            else
            {
                pauseStatsText.text = statsSummary + "\n\n" + codexSummary;
            }
        }

        private string BuildCodexSummary(GameObject player)
        {
            var sb = new System.Text.StringBuilder();

            HymnDeckController deck = player.GetComponent<HymnDeckController>();
            if (deck != null && deck.equippedHymns.Count > 0)
            {
                sb.AppendLine("<b>HYMNS</b>");
                for (int i = 0; i < deck.equippedHymns.Count; i++)
                {
                    HymnAttackData hymn = deck.equippedHymns[i].data;
                    if (hymn == null) continue;
                    string marker = i == deck.activeSlotIndex ? "> " : "- ";
                    string chargeTag = hymn.maxCharges > 0 ? $" [{deck.equippedHymns[i].currentCharges}/{hymn.maxCharges}]" : "";
                    sb.AppendLine($"{marker}{hymn.hymnName}{chargeTag}");
                }
                sb.AppendLine();
            }

            SiblingInventory inv = player.GetComponent<SiblingInventory>();
            if (inv != null)
            {
                if (inv.ExtraLivesRemaining > 0)
                {
                    sb.AppendLine($"<b>EXTRA LIVES:</b> {inv.ExtraLivesRemaining} remaining");
                    sb.AppendLine();
                }
                sb.AppendLine($"<b>RELICS ({inv.collectedRelics.Count})</b>");
                if (inv.collectedRelics.Count == 0)
                {
                    sb.AppendLine("- None yet");
                }
                else
                {
                    for (int i = 0; i < inv.collectedRelics.Count; i++)
                    {
                        EmotionItemData r = inv.collectedRelics[i];
                        if (r != null) sb.AppendLine($"- {r.itemName}: {r.loreDescription}");
                    }
                }
                sb.AppendLine();

                if (inv.grantedBlessings.Count > 0)
                {
                    sb.AppendLine($"<b>BLESSINGS ({inv.grantedBlessings.Count})</b>");
                    for (int i = 0; i < inv.grantedBlessings.Count; i++)
                    {
                        GodBlessingData b = inv.grantedBlessings[i];
                        if (b != null) sb.AppendLine($"- {b.blessingName} ({b.patronGod})");
                    }
                    sb.AppendLine();
                }
            }

            ActiveRelicHolder active = player.GetComponent<ActiveRelicHolder>();
            PixieHolder pixies = player.GetComponent<PixieHolder>();
            if ((active != null && active.equippedActiveRelic != null) || (pixies != null && pixies.equippedPixies.Count > 0))
            {
                sb.AppendLine("<b>COMPANIONS & ACTIVE</b>");
                if (active != null && active.equippedActiveRelic != null)
                {
                    sb.AppendLine($"- Active [R]: {active.equippedActiveRelic.relicName}");
                }
                if (pixies != null)
                {
                    for (int i = 0; i < pixies.equippedPixies.Count; i++)
                    {
                        if (pixies.equippedPixies[i] != null)
                        {
                            sb.AppendLine($"- Pixie: {pixies.equippedPixies[i].pixieName}");
                        }
                    }
                }
                sb.AppendLine();
            }

            DevotionThresholdManager devMgr = player.GetComponent<DevotionThresholdManager>();
            if (devMgr != null && devMgr.AwakenedTransformations.Count > 0)
            {
                sb.AppendLine($"<b>TRANSFORMATIONS ({devMgr.AwakenedTransformations.Count})</b>");
                foreach (GodAspect god in devMgr.AwakenedTransformations)
                {
                    sb.AppendLine($"- {DevotionThresholdManager.GetTransformationTitle(god)} ({god})");
                }
                sb.AppendLine();
            }

            SynergyDetector syn = player.GetComponent<SynergyDetector>();
            if (syn != null && syn.DiscoveredSynergies.Count > 0)
            {
                sb.AppendLine($"<b>SYNERGIES ({syn.DiscoveredSynergies.Count})</b>");
                foreach (string synName in syn.DiscoveredSynergies)
                {
                    sb.AppendLine($"- {synName}");
                }
            }

            return sb.ToString().TrimEnd();
        }

        public void OpenCharacterSelect()
        {
            if (characterSelectPanel == null) return;
            RefreshCharacterSelect();
            characterSelectPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void RefreshCharacterSelect()
        {
            if (characterListContainer == null || characterButtonPrefab == null) return;
            CosmicRunManager mgr = CosmicRunManager.Instance;
            if (mgr == null || mgr.playableCharacters == null) return;

            foreach (Transform child in characterListContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < mgr.playableCharacters.Count; i++)
            {
                SiblingCharacterData charData = mgr.playableCharacters[i];
                if (charData == null) continue;

                GameObject btnObj = Instantiate(characterButtonPrefab, characterListContainer);
                Image portrait = btnObj.transform.Find("Portrait")?.GetComponent<Image>();
                if (portrait != null)
                {
                    portrait.sprite = charData.characterSprite;
                    portrait.color = charData.characterSprite != null ? Color.white : charData.characterTint;
                }
                TextMeshProUGUI label = btnObj.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    label.text = $"{charData.siblingName} ({charData.aspect})\nHP: {charData.startingMaxHealth:F0} | SF: {charData.startingSoulFire:F0} | {charData.loreTagline}";
                }

                if (btnObj.TryGetComponent(out Button btn))
                {
                    btn.onClick.AddListener(() =>
                    {
                        if (characterSeedInput != null && mgr.floorGenerator != null)
                        {
                            mgr.floorGenerator.SetCustomSeed(characterSeedInput.text);
                        }
                        mgr.SelectCharacter(charData);
                        characterSelectPanel.SetActive(false);
                        Time.timeScale = 1f;
                        mgr.StartNewRun();
                    });
                }
            }
        }

        public void OpenPillarHub()
        {
            if (pillarHubPanel == null) return;
            RefreshPillarHub();
            pillarHubPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void ClosePillarHub()
        {
            if (pillarHubPanel != null) pillarHubPanel.SetActive(false);
            Time.timeScale = 1f;
        }

        private void RefreshPillarHub()
        {
            CosmicRunManager mgr = CosmicRunManager.Instance;
            if (hubStarlightText != null && mgr != null)
            {
                int unlocked = CosmicUnlockTracker.GetUnlockedCount();
                int total = CosmicUnlockTracker.GetTotalMilestoneCount();
                int streak = CosmicUnlockTracker.GetCurrentWinStreak();
                hubStarlightText.text = $"Saved Starlight: {mgr.savedStarlight}   |   Secrets: {unlocked}/{total}   |   Win Streak: {streak}";
            }

            if (hubSecretsText != null)
            {
                hubSecretsText.text = CosmicUnlockTracker.GetDetailedSecretsText();
            }

            if (hubUpgradeContainer == null || hubUpgradeButtonPrefab == null || mgr == null) return;

            foreach (Transform child in hubUpgradeContainer)
            {
                Destroy(child.gameObject);
            }

            var upgrades = new (StarlightMetaProgression.MetaUpgradeType type, string title, string bonus)[]
            {
                (StarlightMetaProgression.MetaUpgradeType.MothersHeartHP, "Mother's Heart", "+15 Max Life / rank"),
                (StarlightMetaProgression.MetaUpgradeType.FirstTearSoulFire, "First Tear", "+10 Starting Soul Fire / rank"),
                (StarlightMetaProgression.MetaUpgradeType.CutPower, "32nd Cut", "+3 Base Power / rank"),
                (StarlightMetaProgression.MetaUpgradeType.AstralPouch, "Astral Pouch", "+8 Start Dust / rank")
            };

            foreach (var entry in upgrades)
            {
                int rank = StarlightMetaProgression.GetRank(entry.type);
                int cost = StarlightMetaProgression.GetUpgradeCost(entry.type);
                bool maxed = rank >= StarlightMetaProgression.MaxRankPerUpgrade;

                GameObject btnObj = Instantiate(hubUpgradeButtonPrefab, hubUpgradeContainer);
                TextMeshProUGUI label = btnObj.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    string costStr = maxed ? "MAXED" : $"{cost} Starlight";
                    label.text = $"{entry.title} (Rank {rank}/{StarlightMetaProgression.MaxRankPerUpgrade}) — {entry.bonus} [{costStr}]";
                }

                if (btnObj.TryGetComponent(out Button btn))
                {
                    btn.interactable = !maxed && mgr.savedStarlight >= cost;
                    btn.onClick.AddListener(() =>
                    {
                        if (StarlightMetaProgression.TryPurchaseUpgrade(entry.type, mgr))
                        {
                            RefreshPillarHub();
                        }
                    });
                }
            }
        }

        public void ShowRunSummary(bool victory, int floorReached, int starlightEarned, int totalStarlight)
        {
            if (runSummaryPanel == null) return;

            if (summaryTitleText != null)
            {
                summaryTitleText.text = victory ? "THE COSMOS REBORN" : "RETURN TO THE 100TH BILLION YEAR";
            }

            if (summaryBodyText != null)
            {
                CosmicRunManager mgr = CosmicRunManager.Instance;
                string telemetryLine = mgr != null
                    ? $"\nRun Time: {mgr.GetFormattedRunTime()} | Rooms Cleared: {mgr.roomsCleared} | Foes Slain: {mgr.enemiesDefeated}"
                    : string.Empty;

                summaryBodyText.text =
                    $"Floor Reached: {floorReached}\n" +
                    $"Starlight Earned: +{starlightEarned}  |  Win Streak: {CosmicUnlockTracker.GetCurrentWinStreak()} (Best: {CosmicUnlockTracker.GetBestWinStreak()})\n" +
                    $"Total Starlight: {totalStarlight}" +
                    telemetryLine;
            }

            if (summaryVictoryLapButton != null)
            {
                summaryVictoryLapButton.gameObject.SetActive(victory);
            }

            runSummaryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
