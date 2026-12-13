using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CosmicMythos
{
    /// <summary>
    /// Orchestrates 2D roguelike runs: character selection, starting in the central island,
    /// advancing floors, resetting player state on a new cycle, and persisting Starlight.
    /// </summary>
    public class CosmicRunManager : MonoBehaviour
    {
        public static CosmicRunManager Instance { get; private set; }

        [Header("Core References")]
        public CosmicFloorGenerator2D floorGenerator;
        public GameObject playerObject;
        public CosmicHUDController hudController;
        public GameObject pillarHubUI;
        public GameObject runSummaryPanel;

        [Header("Playable Siblings")]
        public List<SiblingCharacterData> playableCharacters = new List<SiblingCharacterData>();
        public SiblingCharacterData selectedCharacter;

        [Header("Run & Act Rules")]
        public int maxFloorsPerRun = 10; // 5 Gods x 2 Floors each
        public int currentFloor = 1;
        public int victoryLapCount = 0;
        public float quickRestartHoldDuration = 0.65f;

        public float EnemyHealthLoopMultiplier => 1f + victoryLapCount * 0.45f;

        /// <summary>
        /// Computes floor-scaled boss HP multiplier and reports whether the current floor
        /// is the final Heart of ~ climax floor for the active cycle.
        /// </summary>
        public static float GetScaledBossHealthMultiplier(out bool isFinalClimax)
        {
            CosmicRunManager mgr = Instance;
            int floor = mgr != null ? mgr.currentFloor : 1;
            float loopScale = mgr != null ? mgr.EnemyHealthLoopMultiplier : 1f;
            isFinalClimax = mgr != null && mgr.currentFloor >= mgr.maxFloorsPerRun;
            float floorScale = 1f + Mathf.Max(0, floor - 1) * 0.14f;
            if (isFinalClimax) floorScale *= 1.25f;
            return floorScale * loopScale;
        }

        public static float GetScaledStandardEnemyHealthMultiplier()
        {
            CosmicRunManager mgr = Instance;
            int floor = mgr != null ? mgr.currentFloor : 1;
            float loopScale = mgr != null ? mgr.EnemyHealthLoopMultiplier : 1f;
            return (1f + Mathf.Max(0, floor - 1) * 0.12f) * loopScale;
        }

        [Header("Run Telemetry")]
        public float runElapsedSeconds = 0f;
        public int roomsCleared = 0;
        public int enemiesDefeated = 0;

        [Header("Persistent Meta-Progression")]
        public int savedStarlight = 0;
        public int currentRunStarlightEarned = 0;

        private const string STARLIGHT_PREF_KEY = "Cosmos_SavedStarlight";
        private float _restartHoldTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            savedStarlight = PlayerPrefs.GetInt(STARLIGHT_PREF_KEY, 0);
        }

        private void Start()
        {
            if (playerObject != null && playerObject.TryGetComponent(out CosmicHealth playerHealth))
            {
                playerHealth.onDeath.AddListener(OnPlayerDefeated);
            }

            UpdateFloorBanner();
        }

        private void Update()
        {
            if (Time.timeScale > 0f && playerObject != null && playerObject.activeInHierarchy)
            {
                runElapsedSeconds += Time.deltaTime;
            }

            if (Input.GetKey(KeyCode.Backspace))
            {
                _restartHoldTimer += Time.unscaledDeltaTime;
                if (_restartHoldTimer >= quickRestartHoldDuration)
                {
                    _restartHoldTimer = 0f;
                    StartNewRun();
                }
            }
            else
            {
                _restartHoldTimer = 0f;
            }
        }

        public void StartNewRun()
        {
            Time.timeScale = 1f;
            currentFloor = 1;
            victoryLapCount = 0;
            maxFloorsPerRun = 10;
            currentRunStarlightEarned = 0;
            runElapsedSeconds = 0f;
            roomsCleared = 0;
            enemiesDefeated = 0;
            GodShrineDeal2D.BloodPactsTakenThisRun = 0;
            ShopGreedAmbush2D.GreedFoughtThisRun = false;

            if (pillarHubUI != null) pillarHubUI.SetActive(false);
            if (runSummaryPanel != null) runSummaryPanel.SetActive(false);

            ResetPlayerForNewRun();
            CleanupFloorScopedObjects();

            if (floorGenerator != null)
            {
                floorGenerator.ResetGodRotation();
                floorGenerator.GenerateFloor(currentFloor);
            }

            TeleportPlayerToStartIsland();
            UpdateFloorBanner();
        }

        public void CompleteCurrentFloor()
        {
            if (currentFloor >= maxFloorsPerRun)
            {
                HandleRunVictory();
                return;
            }

            AdvanceFloorAndSyncPlayer();
        }

        public void StartVictoryLap()
        {
            victoryLapCount++;
            maxFloorsPerRun += 10;
            Time.timeScale = 1f;
            if (runSummaryPanel != null) runSummaryPanel.SetActive(false);
            AdvanceFloorAndSyncPlayer();
        }

        private void AdvanceFloorAndSyncPlayer()
        {
            TransitionToFloor(incrementFloor: true);
        }

        /// <summary>
        /// Isaac Forget Me Now / 5-Pip Dice effect: regenerates the current floor layout
        /// cleanly at the same floor depth for fresh encounters, Relics, and Boss rewards.
        /// </summary>
        public void RerollCurrentFloorForDice()
        {
            TransitionToFloor(incrementFloor: false);
            CosmicModalUIController.Instance?.ShowPickupBanner("FORGET THE ~ (5-PIP DIE)", $"Floor {currentFloor} shifted anew!");
        }

        private void TransitionToFloor(bool incrementFloor)
        {
            if (incrementFloor)
            {
                currentFloor++;
                if (currentFloor >= 3)
                {
                    CosmicUnlockTracker.TryUnlock(CosmicUnlockId.Floor2Mastery);
                }
            }

            if (playerObject != null && playerObject.TryGetComponent(out RunCurrencyWallet wallet))
            {
                wallet.ResetFloorGoldenFlags();
            }

            CleanupFloorScopedObjects();

            if (floorGenerator != null)
            {
                if (incrementFloor) floorGenerator.AdvanceToNextFloor();
                else floorGenerator.GenerateFloor(currentFloor);
            }

            TeleportPlayerToStartIsland();
            UpdateFloorBanner();
        }

        public void RecordRoomCleared() => roomsCleared++;
        public void RecordEnemyDefeated()
        {
            enemiesDefeated++;
            CosmicUnlockTracker.RecordEnemyKill();
        }

        public string GetFormattedRunTime()
        {
            int totalSec = Mathf.FloorToInt(runElapsedSeconds);
            return $"{totalSec / 60:00}:{totalSec % 60:00}";
        }

        public void AddStarlight(int amount)
        {
            if (amount <= 0) return;
            currentRunStarlightEarned += amount;
            savedStarlight += amount;
            PlayerPrefs.SetInt(STARLIGHT_PREF_KEY, savedStarlight);
            PlayerPrefs.Save();
        }

        public bool TrySpendSavedStarlight(int amount)
        {
            if (amount <= 0 || savedStarlight < amount) return false;
            savedStarlight -= amount;
            PlayerPrefs.SetInt(STARLIGHT_PREF_KEY, savedStarlight);
            PlayerPrefs.Save();
            return true;
        }

        public void ReturnToPillarHub()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void SelectCharacter(SiblingCharacterData character)
        {
            if (character != null) selectedCharacter = character;
        }

        private void ResetPlayerForNewRun()
        {
            if (playerObject == null) return;
            playerObject.SetActive(true);

            int startDust = 15 + StarlightMetaProgression.GetBonusStartingDust() + CosmicUnlockTracker.GetBonusStartingDust();
            int startSparks = 2 + StarlightMetaProgression.GetBonusStartingSparks() + CosmicUnlockTracker.GetBonusStartingSparks();

            if (playerObject.TryGetComponent(out RunCurrencyWallet wallet)) wallet.ResetForNewRun(startDust, 1, startSparks);
            if (playerObject.TryGetComponent(out SiblingInventory inv)) inv.ResetForNewRun();
            if (playerObject.TryGetComponent(out PixieHolder pixie)) pixie.ResetForNewRun();
            if (playerObject.TryGetComponent(out EchoHolder echo)) echo.ClearSlotForNewRun();
            if (playerObject.TryGetComponent(out SiblingStats statsCleanup)) statsCleanup.ResetCapsuleBonuses();
            if (AstralCapsuleSystem.Instance != null) AstralCapsuleSystem.Instance.ResetTableForNewRun();
            if (playerObject.TryGetComponent(out DevotionThresholdManager devMgr)) devMgr.ResetForNewRun();
            if (playerObject.TryGetComponent(out SynergyDetector syn)) syn.ResetForNewRun();

            float bonusHp = StarlightMetaProgression.GetBonusMaxHealth() + CosmicUnlockTracker.GetBonusMaxHealth();
            float bonusSf = StarlightMetaProgression.GetBonusStartingSoulFire() + CosmicUnlockTracker.GetBonusStartingSoulFire();
            float bonusPower = StarlightMetaProgression.GetBonusBasePower() + CosmicUnlockTracker.GetBonusBasePower();
            float bonusFortune = CosmicUnlockTracker.GetBonusBaseFortune();

            if (selectedCharacter != null)
            {
                if (playerObject.TryGetComponent(out SiblingStats stats))
                {
                    stats.basePower = selectedCharacter.basePower + bonusPower;
                    stats.baseCadence = selectedCharacter.baseCadence;
                    stats.baseVelocity = selectedCharacter.baseVelocity;
                    stats.baseReach = selectedCharacter.baseReach;
                    stats.baseMoveSpeed = selectedCharacter.baseMoveSpeed;
                    stats.baseAgility = selectedCharacter.baseAgility;
                    stats.baseFortune = bonusFortune;
                    stats.baseBonusCharges = selectedCharacter.baseBonusCharges;
                    stats.RecalculateStats();
                }

                if (playerObject.TryGetComponent(out CosmicHealth health))
                {
                    health.maxHealth = selectedCharacter.startingMaxHealth + bonusHp;
                    health.startingSoulFire = selectedCharacter.startingSoulFire + bonusSf;
                    health.ResetHealthForNewRun();
                }

                if (playerObject.TryGetComponent(out HymnDeckController deck))
                {
                    deck.starterHymn = selectedCharacter.starterHymn;
                    deck.ResetDeckForNewRun();
                    for (int i = 0; i < selectedCharacter.extraStartingHymns.Count; i++)
                    {
                        deck.AddHymn(selectedCharacter.extraStartingHymns[i]);
                    }
                    if (deck.equippedHymns.Count > 1) deck.SelectLastHymn();
                }

                if (inv != null)
                {
                    for (int i = 0; i < selectedCharacter.startingRelics.Count; i++)
                    {
                        inv.AddRelic(selectedCharacter.startingRelics[i]);
                    }
                }

                if (pixie != null && selectedCharacter.startingPixie != null)
                {
                    pixie.EquipPixie(selectedCharacter.startingPixie, Vector3.zero);
                }

                if (playerObject.TryGetComponent(out ActiveRelicHolder activeRelic) && selectedCharacter.startingActiveRelic != null)
                {
                    activeRelic.equippedActiveRelic = selectedCharacter.startingActiveRelic;
                    activeRelic.currentCharge = selectedCharacter.startingActiveRelic.maxChargeRequirement;
                }

                if (echo != null && selectedCharacter.startingEcho != null)
                {
                    echo.heldEcho = selectedCharacter.startingEcho;
                }

                if (playerObject.TryGetComponent(out SpriteRenderer sr))
                {
                    if (selectedCharacter.characterSprite != null)
                    {
                        sr.sprite = selectedCharacter.characterSprite;
                        sr.color = Color.white;
                    }
                    else
                    {
                        sr.color = selectedCharacter.characterTint;
                    }
                }

                if (playerObject.TryGetComponent(out SiblingSignaturePassive sig))
                {
                    sig.ResetForAspect(selectedCharacter.aspect);
                }
            }
            else
            {
                if (playerObject.TryGetComponent(out SiblingStats stats))
                {
                    stats.basePower += bonusPower;
                    stats.baseFortune += bonusFortune;
                    stats.RecalculateStats();
                }
                if (playerObject.TryGetComponent(out CosmicHealth health))
                {
                    health.maxHealth += bonusHp;
                    health.startingSoulFire += bonusSf;
                    health.ResetHealthForNewRun();
                }
                if (playerObject.TryGetComponent(out HymnDeckController deck)) deck.ResetDeckForNewRun();
            }

            if (devMgr != null) devMgr.EvaluateThresholds();
        }

        private void TeleportPlayerToStartIsland()
        {
            if (playerObject == null) return;
            playerObject.SetActive(true);

            if (playerObject.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = Vector2.zero;
            }
            playerObject.transform.position = Vector3.zero;

            if (CosmicCamera2D.Instance != null)
            {
                CosmicCamera2D.Instance.SetRoomFocus(Vector2.zero);
                CosmicCamera2D.Instance.SnapToTarget();
            }
        }

        private void UpdateFloorBanner()
        {
            if (floorGenerator == null) return;
            string loopSuffix = victoryLapCount > 0 ? $" [LOOP {victoryLapCount + 1}]" : string.Empty;
            string title = $"FLOOR {currentFloor} — {floorGenerator.activeGodTheme.ToString().ToUpper()}{loopSuffix}";
            CosmicAudioManager.Instance?.SetFloorTheme(floorGenerator.activeGodTheme);
            if (hudController != null)
            {
                hudController.SetChapterBanner(title);
            }

            if (CosmicModalUIController.Instance != null)
            {
                string subtitle = currentFloor % 2 == 0
                    ? "The Cosmic Forge has awakened in the Shop!"
                    : $"Aspect of {floorGenerator.activeGodTheme}";

                if (FloorCurseManager.Instance != null && FloorCurseManager.Instance.activeCurse != FloorCurseType.None)
                {
                    subtitle = FloorCurseManager.Instance.GetCurseBannerLabel();
                }

                CosmicModalUIController.Instance.ShowPickupBanner(title, subtitle);
            }
        }

        private void OnPlayerDefeated()
        {
            CosmicUnlockTracker.RecordRunOutcome(false);
            if (CosmicModalUIController.Instance != null)
            {
                CosmicModalUIController.Instance.ShowRunSummary(false, currentFloor, currentRunStarlightEarned, savedStarlight);
                return;
            }
            if (runSummaryPanel != null) runSummaryPanel.SetActive(true);
        }

        private void HandleRunVictory()
        {
            CosmicUnlockTracker.TryUnlock(CosmicUnlockId.CosmosAscendant);
            CosmicUnlockTracker.RecordRunOutcome(true);
            CosmicAudioManager.Instance?.PlayVictory();
            AddStarlight(50);
            if (CosmicModalUIController.Instance != null)
            {
                CosmicModalUIController.Instance.ShowRunSummary(true, currentFloor, currentRunStarlightEarned, savedStarlight);
                return;
            }
            if (runSummaryPanel != null) runSummaryPanel.SetActive(true);
        }

        private void CleanupFloorScopedObjects()
        {
            BossHealthBarUI.Instance?.ForceHide();
            DestroyAll<FloorPortalTrigger2D>();
            DestroyAll<StarNodeTether2D>();
            DestroyAll<CosmicProjectile2D>();
            DestroyAll<EnemyProjectile2D>();
            DestroyAll<GodShrineDeal2D>();
            DestroyAll<HymnDraftChest2D>();
            DestroyAll<RelicWorldPickup2D>();
            DestroyAll<CurrencyWorldPickup2D>();
            DestroyAll<HealthPickup2D>();
            DestroyAll<SoulFirePickup2D>();
            DestroyAll<VoidAshPickup2D>();
            DestroyAll<AstralBatteryPickup2D>();
            DestroyAll<EchoWorldPickup2D>();
            DestroyAll<PixiePickup2D>();
            DestroyAll<ActiveRelicWorldPickup2D>();
            DestroyAll<CosmicChest2D>();
            DestroyAll<ChallengeShrine2D>();
            DestroyAll<FortuneAltar2D>();
            DestroyAll<SoulBrazier2D>();
            DestroyAll<CapsuleWorldPickup2D>();
            DestroyAll<SacrificeFloorPad2D>();
            DestroyAll<BlightCloudHazard2D>();
            DestroyAll<ExplosiveOrbProjectile2D>();
            DestroyAll<KeyBeggarNPC2D>();
            DestroyAll<BloodBeggarNPC2D>();
            DestroyAll<CosmicSlotMachine2D>();
            DestroyAll<PrayerStatueBoss2D>();
            DestroyAll<BossRushAltar2D>();
            DestroyAll<AstralCrawlspace2D>();
            DestroyAll<AstralDiceAltar2D>();
            AstralCrawlspace2D.CrawlspacesThisFloor = 0;
        }

        private static void DestroyAll<T>() where T : Component
        {
            T[] instances = FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < instances.Length; i++)
            {
                if (instances[i] != null)
                {
                    Destroy(instances[i].gameObject);
                }
            }
        }
    }
}
