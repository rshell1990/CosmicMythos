using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Full 2D Roguelike HUD binding player HP, Floor/God title, fanned Hymn Deck cards,
    /// Relic bar, Active Relic charge, Held Echo, Currency counters, and 5-God Devotion.
    /// </summary>
    public class CosmicHUDController : MonoBehaviour
    {
        [Header("Player Systems")]
        public CosmicHealth playerHealth;
        public SiblingInventory playerInventory;
        public HymnDeckController playerDeck;
        public RunCurrencyWallet playerWallet;
        public EchoHolder playerEchoHolder;
        public ActiveRelicHolder playerActiveRelic;
        public PixieHolder playerPixieHolder;
        public SiblingSignaturePassive playerSignature;
        public SiblingStats playerStats;

        [Header("Health & Floor Banner")]
        public Slider healthSlider;
        public TextMeshProUGUI healthText;
        public TextMeshProUGUI chapterTitleText;
        public TextMeshProUGUI runTimerText;

        [Header("Soul Fire Health Window")]
        public GameObject soulFireWindowRoot;
        public Slider soulFireSlider;
        public TextMeshProUGUI soulFireText;
        public bool hideSoulFireWindowWhenEmpty = false;

        [Header("Hymn Deck Fan (Bottom-Left)")]
        public Transform hymnDeckContainer;
        public GameObject hymnSlotUIPrefab;
        public bool useFanLayout = true;
        public float fanHorizontalSpacing = 74f;
        public float fanArcDropY = 8f;
        public float fanTiltDegrees = 7f;
        public float activePopOffsetY = 22f;
        public float activeCardScale = 1.15f;
        public Slider activeHymnChargeBar;
        public TextMeshProUGUI activeHymnChargeLabel;

        [Header("Collected Relics Bar")]
        public Transform relicIconContainer;
        public GameObject relicIconPrefab;

        [Header("Currency & Consumables (Top-Left)")]
        public TextMeshProUGUI dustText;
        public TextMeshProUGUI keysText;
        public TextMeshProUGUI sparksText;

        [Header("Held 1-Use Echo, Active Relic & Pixie")]
        public Image echoIconImage;
        public TextMeshProUGUI echoNameText;
        public Image activeRelicIconImage;
        public TextMeshProUGUI activeRelicChargeText;
        public TextMeshProUGUI pixieStatusText;
        public TextMeshProUGUI signatureStatusText;

        [Header("5-God Devotion Readouts (Top-Right)")]
        public TextMeshProUGUI lifeDevotionText;
        public TextMeshProUGUI deathDevotionText;
        public TextMeshProUGUI elementsDevotionText;
        public TextMeshProUGUI fateDevotionText;
        public TextMeshProUGUI dreamsDevotionText;
        public bool hideZeroDevotion = false;

        [Header("Found HUD Live Stats (Mid-Left)")]
        public TextMeshProUGUI foundStatsText;

        [Header("Screen Damage Feedback")]
        public Image hitFlashOverlay;

        private readonly List<GameObject> _spawnedDeckSlots = new List<GameObject>();
        private int _lastRelicCount = -1;
        private float _lastKnownHp = -1f;
        private float _lastKnownSoulFire = -1f;
        private Color _hitFlashColor = new Color(0.95f, 0.15f, 0.22f, 0f);

        private void Start()
        {
            if (playerHealth != null)
            {
                playerHealth.onHealthChanged.AddListener(UpdateHealthUI);
                playerHealth.onSoulFireChanged.AddListener(UpdateSoulFireUI);
                UpdateHealthUI(playerHealth.currentHealth, playerHealth.maxHealth);
                UpdateSoulFireUI(playerHealth.soulFire, playerHealth.maxSoulFire);
            }
        }

        private void Update()
        {
            UpdateCurrencies();
            UpdateEchoSlot();
            UpdateActiveRelicSlot();
            UpdatePixieStatus();
            UpdateSignatureStatus();
            UpdateDevotionCounters();
            UpdateFoundStats();
            UpdateHymnDeckBar();
            UpdateRunTimer();
            UpdateHitFlash();

            if (playerInventory != null && playerInventory.collectedRelics.Count != _lastRelicCount)
            {
                RefreshRelicBar(playerInventory.collectedRelics);
                _lastRelicCount = playerInventory.collectedRelics.Count;
            }
        }

        public void UpdateHealthUI(float current, float max)
        {
            bool unknown = FloorCurseManager.IsUnknownCurseActive;

            if (healthSlider != null)
            {
                healthSlider.maxValue = max;
                healthSlider.value = unknown ? 0f : current;
            }

            if (healthText != null)
            {
                healthText.text = unknown ? "??? / ???" : $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
            }

            if (_lastKnownHp >= 0f && current < _lastKnownHp - 0.01f)
            {
                TriggerHitFlash(new Color(0.95f, 0.18f, 0.24f, 0.28f));
            }
            _lastKnownHp = current;
        }

        public void UpdateSoulFireUI(float current, float max)
        {
            bool unknown = FloorCurseManager.IsUnknownCurseActive;
            float voidAshAmt = playerHealth != null ? playerHealth.voidAsh : 0f;

            if (soulFireWindowRoot != null && hideSoulFireWindowWhenEmpty)
            {
                soulFireWindowRoot.SetActive(unknown || current > 0f || voidAshAmt > 0f);
            }

            if (soulFireSlider != null)
            {
                soulFireSlider.maxValue = Mathf.Max(1f, max);
                soulFireSlider.value = unknown ? 0f : current;
            }

            if (soulFireText != null)
            {
                if (unknown)
                {
                    soulFireText.text = "Soul Fire: ???";
                }
                else
                {
                    string shieldTag = (playerHealth != null && playerHealth.mantleShieldActive) ? " [SHIELD]" : string.Empty;
                    string voidTag = voidAshAmt > 0f ? $"  |  Void Ash: {Mathf.CeilToInt(voidAshAmt)}" : string.Empty;
                    soulFireText.text = $"Soul Fire: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}{shieldTag}{voidTag}";
                }
            }

            if (_lastKnownSoulFire >= 0f && current < _lastKnownSoulFire - 0.01f)
            {
                TriggerHitFlash(new Color(0.38f, 0.72f, 1f, 0.26f));
            }
            _lastKnownSoulFire = current;
        }

        private void TriggerHitFlash(Color c)
        {
            if (hitFlashOverlay == null) return;
            _hitFlashColor = c;
            hitFlashOverlay.color = _hitFlashColor;
        }

        private void UpdateHitFlash()
        {
            if (hitFlashOverlay == null || _hitFlashColor.a <= 0f) return;
            _hitFlashColor.a = Mathf.MoveTowards(_hitFlashColor.a, 0f, Time.unscaledDeltaTime * 1.6f);
            hitFlashOverlay.color = _hitFlashColor;
        }

        public void SetChapterBanner(string chapterTitle)
        {
            if (chapterTitleText != null) chapterTitleText.text = chapterTitle;
        }

        private void UpdateCurrencies()
        {
            if (playerWallet == null) return;
            if (dustText != null) dustText.text = $"Dust: {playerWallet.cosmicDust}";
            if (keysText != null)
            {
                keysText.text = playerWallet.hasGoldenKey
                    ? $"Keys: {playerWallet.astralKeys} <color=#FFD966>[GOLD]</color>"
                    : $"Keys: {playerWallet.astralKeys}";
            }
            if (sparksText != null)
            {
                sparksText.text = playerWallet.hasGoldenSpark
                    ? $"Sparks: {playerWallet.shatterSparks} <color=#FFD966>[GOLD]</color>"
                    : $"Sparks: {playerWallet.shatterSparks}";
            }
        }

        private void UpdateEchoSlot()
        {
            if (playerEchoHolder == null) return;

            if (playerEchoHolder.HasCapsule)
            {
                AstralCapsuleSystem sys = AstralCapsuleSystem.GetOrEnsureInstance();
                if (echoIconImage != null)
                {
                    echoIconImage.enabled = true;
                    echoIconImage.color = sys.GetColorSwatch(playerEchoHolder.heldCapsuleColor);
                }
                if (echoNameText != null)
                {
                    echoNameText.text = $"[{playerEchoHolder.activateKey}] {sys.GetDisplayName(playerEchoHolder.heldCapsuleColor)}";
                }
            }
            else if (playerEchoHolder.heldEcho != null)
            {
                if (echoIconImage != null)
                {
                    echoIconImage.enabled = playerEchoHolder.heldEcho.icon != null;
                    echoIconImage.color = Color.white;
                    echoIconImage.sprite = playerEchoHolder.heldEcho.icon;
                }
                if (echoNameText != null)
                {
                    echoNameText.text = $"[{playerEchoHolder.activateKey}] {playerEchoHolder.heldEcho.echoName}";
                }
            }
            else
            {
                if (echoIconImage != null)
                {
                    echoIconImage.enabled = false;
                    echoIconImage.color = Color.white;
                }
                if (echoNameText != null) echoNameText.text = "1-Use Echo";
            }
        }

        private void UpdateActiveRelicSlot()
        {
            if (playerActiveRelic == null) return;

            ActiveRelicData relic = playerActiveRelic.equippedActiveRelic;
            if (relic != null)
            {
                if (activeRelicIconImage != null)
                {
                    activeRelicIconImage.enabled = relic.icon != null;
                    activeRelicIconImage.sprite = relic.icon;
                }

                if (activeRelicChargeText != null)
                {
                    string status;
                    if (playerActiveRelic.IsReady)
                    {
                        status = playerActiveRelic.currentCharge >= relic.maxChargeRequirement * 2f - 0.01f
                            ? "OVERCHARGED (2x)"
                            : (playerActiveRelic.currentCharge > relic.maxChargeRequirement + 0.01f
                                ? $"READY ({Mathf.FloorToInt(playerActiveRelic.currentCharge)}/{Mathf.CeilToInt(playerActiveRelic.EffectiveMaxCharge)})"
                                : "READY");
                    }
                    else
                    {
                        status = $"{Mathf.FloorToInt(playerActiveRelic.currentCharge)}/{Mathf.CeilToInt(relic.maxChargeRequirement)}";
                    }
                    activeRelicChargeText.text = $"[{playerActiveRelic.activateKey}] {relic.relicName}: {status}";
                }
            }
            else
            {
                if (activeRelicIconImage != null) activeRelicIconImage.enabled = false;
                if (activeRelicChargeText != null) activeRelicChargeText.text = $"[{playerActiveRelic.activateKey}] Empty Relic";
            }
        }

        private void UpdatePixieStatus()
        {
            if (pixieStatusText == null || playerPixieHolder == null) return;

            if (playerPixieHolder.equippedPixies.Count > 0 && playerPixieHolder.equippedPixies[0] != null)
            {
                string names = string.Join(", ", playerPixieHolder.equippedPixies.ConvertAll(p => p != null ? p.pixieName : ""));
                pixieStatusText.text = $"Pixie: {names}";
            }
            else
            {
                pixieStatusText.text = "Pixie: None";
            }
        }

        private void UpdateSignatureStatus()
        {
            if (signatureStatusText == null || playerSignature == null) return;
            signatureStatusText.text = playerSignature.GetHudStatusText();
        }

        private void UpdateRunTimer()
        {
            if (runTimerText == null) return;
            CosmicRunManager mgr = CosmicRunManager.Instance;
            if (mgr == null) return;

            string seedTag = mgr.floorGenerator != null ? $"  |  Seed: COSM-{mgr.floorGenerator.ActiveRunSeed}" : "";
            string curseTag = FloorCurseManager.Instance != null && FloorCurseManager.Instance.activeCurse != FloorCurseType.None
                ? $"  |  {FloorCurseManager.Instance.activeCurse.ToString().Replace("CurseOfThe", "Curse: ")}"
                : "";
            runTimerText.text = $"{mgr.GetFormattedRunTime()}  |  Rooms: {mgr.roomsCleared}{seedTag}{curseTag}";
        }

        private void UpdateDevotionCounters()
        {
            if (playerDeck == null) return;

            UpdateDevotionLine(lifeDevotionText, "Life", playerDeck.GetDevotion(GodAspect.Life));
            UpdateDevotionLine(deathDevotionText, "Death", playerDeck.GetDevotion(GodAspect.Death));
            UpdateDevotionLine(elementsDevotionText, "Elements", playerDeck.GetDevotion(GodAspect.Elements));
            UpdateDevotionLine(fateDevotionText, "Fate", playerDeck.GetDevotion(GodAspect.Fate));
            UpdateDevotionLine(dreamsDevotionText, "Dreams", playerDeck.GetDevotion(GodAspect.Dreams));
        }

        private void UpdateDevotionLine(TextMeshProUGUI label, string godName, int value)
        {
            if (label == null) return;
            label.gameObject.SetActive(!hideZeroDevotion || value > 0);
            label.text = $"{godName}  {value}";
        }

        private void UpdateFoundStats()
        {
            if (foundStatsText == null || playerStats == null) return;

            string crownTag = playerStats.IsCrownActive ? " <color=#FFD966>[x1.65]</color>" : string.Empty;
            string rageTag = playerStats.IsBabylonRageActive ? " <color=#FF6B6B>[SUN]</color>" : string.Empty;
            string shieldTag = (playerHealth != null && playerHealth.mantleShieldActive) ? "\n<color=#8BE9FD>[MANTLE READY]</color>" : string.Empty;

            foundStatsText.text =
                $"PWR  {playerStats.Power:F1}{crownTag}{rageTag}\n" +
                $"CAD  {playerStats.Cadence:F2}x\n" +
                $"VEL  {playerStats.Velocity:F1}\n" +
                $"RCH  {playerStats.Reach:F1}\n" +
                $"SPD  {playerStats.MoveSpeed:F1}\n" +
                $"AGL  {playerStats.Agility:F2}x\n" +
                $"FRT  {playerStats.Fortune:F1}\n" +
                $"SPL  {1 << playerStats.SplitGenerations}x{shieldTag}";
        }

        private void UpdateHymnDeckBar()
        {
            if (playerDeck == null || hymnDeckContainer == null || hymnSlotUIPrefab == null) return;

            while (_spawnedDeckSlots.Count < playerDeck.equippedHymns.Count)
            {
                _spawnedDeckSlots.Add(Instantiate(hymnSlotUIPrefab, hymnDeckContainer));
            }
            while (_spawnedDeckSlots.Count > playerDeck.equippedHymns.Count)
            {
                int last = _spawnedDeckSlots.Count - 1;
                Destroy(_spawnedDeckSlots[last]);
                _spawnedDeckSlots.RemoveAt(last);
            }

            int count = playerDeck.equippedHymns.Count;
            int bonusCharges = playerStats != null ? playerStats.BonusCharges : 0;
            float centerOffset = (count - 1) * 0.5f;

            for (int i = 0; i < count; i++)
            {
                var slotData = playerDeck.equippedHymns[i];
                GameObject uiObj = _spawnedDeckSlots[i];
                bool isActive = i == playerDeck.activeSlotIndex;

                Transform activeFrame = uiObj.transform.Find("ActiveFrame");
                if (activeFrame != null) activeFrame.gameObject.SetActive(isActive);

                Image iconImg = uiObj.transform.Find("CardIcon")?.GetComponent<Image>();
                if (iconImg != null && slotData.data != null && slotData.data.cardArt != null)
                {
                    iconImg.sprite = slotData.data.cardArt;
                }

                TextMeshProUGUI titleTxt = uiObj.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
                if (titleTxt != null && slotData.data != null)
                {
                    titleTxt.text = slotData.data.hymnName;
                }

                TextMeshProUGUI chargeTxt = uiObj.transform.Find("ChargeText")?.GetComponent<TextMeshProUGUI>();
                if (chargeTxt != null && slotData.data != null)
                {
                    if (slotData.data.maxCharges > 0)
                    {
                        int maxC = slotData.data.maxCharges + bonusCharges;
                        chargeTxt.text = $"{slotData.currentCharges}/{maxC}";
                    }
                    else
                    {
                        chargeTxt.text = "∞";
                    }
                }

                if (useFanLayout && uiObj.TryGetComponent(out RectTransform rt))
                {
                    float offset = i - centerOffset;
                    float x = offset * fanHorizontalSpacing;
                    float y = -Mathf.Abs(offset) * fanArcDropY + (isActive ? activePopOffsetY : 0f);
                    float tilt = -offset * fanTiltDegrees;

                    rt.anchoredPosition = new Vector2(x, y);
                    rt.localRotation = Quaternion.Euler(0f, 0f, isActive ? 0f : tilt);
                    rt.localScale = Vector3.one * (isActive ? activeCardScale : 1f);
                }
            }

            if (useFanLayout && playerDeck.activeSlotIndex >= 0 && playerDeck.activeSlotIndex < _spawnedDeckSlots.Count)
            {
                _spawnedDeckSlots[playerDeck.activeSlotIndex].transform.SetAsLastSibling();
            }

            UpdateActiveChargeSummary(bonusCharges);
        }

        private void UpdateActiveChargeSummary(int bonusCharges)
        {
            if (playerDeck.equippedHymns.Count == 0) return;
            var activeSlot = playerDeck.equippedHymns[playerDeck.activeSlotIndex];
            if (activeSlot.data == null) return;

            if (activeSlot.data.maxCharges > 0)
            {
                int maxC = activeSlot.data.maxCharges + bonusCharges;
                if (activeHymnChargeBar != null)
                {
                    activeHymnChargeBar.gameObject.SetActive(true);
                    activeHymnChargeBar.maxValue = maxC;
                    activeHymnChargeBar.value = activeSlot.currentCharges;
                }
                if (activeHymnChargeLabel != null)
                {
                    activeHymnChargeLabel.text = activeSlot.currentCharges <= 0
                        ? $"RECHARGING... (0/{maxC})"
                        : $"{activeSlot.currentCharges}/{maxC} Charges";
                }
            }
            else
            {
                if (activeHymnChargeBar != null)
                {
                    activeHymnChargeBar.gameObject.SetActive(true);
                    activeHymnChargeBar.maxValue = 1;
                    activeHymnChargeBar.value = 1;
                }
                if (activeHymnChargeLabel != null)
                {
                    activeHymnChargeLabel.text = "Unlimited Casts";
                }
            }
        }

        private void RefreshRelicBar(List<EmotionItemData> items)
        {
            if (relicIconContainer == null || relicIconPrefab == null) return;

            foreach (Transform child in relicIconContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] == null) continue;
                GameObject iconObj = Instantiate(relicIconPrefab, relicIconContainer);
                if (iconObj.TryGetComponent(out Image img) && items[i].icon != null)
                {
                    img.sprite = items[i].icon;
                }
            }
        }
    }
}
