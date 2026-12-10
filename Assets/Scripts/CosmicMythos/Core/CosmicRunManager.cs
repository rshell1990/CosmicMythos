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
        public float quickRestartHoldDuration = 0.65f;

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
            currentRunStarlightEarned = 0;
            runElapsedSeconds = 0f;
            roomsCleared = 0;
            enemiesDefeated = 0;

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

            currentFloor++;
            CleanupFloorScopedObjects();

            if (floorGenerator != null)
            {
                floorGenerator.AdvanceToNextFloor();
            }

            TeleportPlayerToStartIsland();
            UpdateFloorBanner();
        }

        public void RecordRoomCleared() => roomsCleared++;
        public void RecordEnemyDefeated() => enemiesDefeated++;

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

            int startDust = 15 + StarlightMetaProgression.GetBonusStartingDust();
            int startSparks = 2 + StarlightMetaProgression.GetBonusStartingSparks();

            if (playerObject.TryGetComponent(out RunCurrencyWallet wallet)) wallet.ResetForNewRun(startDust, 1, startSparks);
            if (playerObject.TryGetComponent(out SiblingInventory inv)) inv.ResetForNewRun();
            if (playerObject.TryGetComponent(out PixieHolder pixie)) pixie.ResetForNewRun();
            if (playerObject.TryGetComponent(out EchoHolder echo)) echo.ClearSlotForNewRun();
            if (playerObject.TryGetComponent(out SiblingStats statsCleanup)) statsCleanup.ResetCapsuleBonuses();
            if (AstralCapsuleSystem.Instance != null) AstralCapsuleSystem.Instance.ResetTableForNewRun();
            if (playerObject.TryGetComponent(out DevotionThresholdManager devMgr)) devMgr.ResetForNewRun();
            if (playerObject.TryGetComponent(out SynergyDetector syn)) syn.ResetForNewRun();

            float bonusHp = StarlightMetaProgression.GetBonusMaxHealth();
            float bonusSf = StarlightMetaProgression.GetBonusStartingSoulFire();
            float bonusPower = StarlightMetaProgression.GetBonusBasePower();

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
                    sr.color = selectedCharacter.characterTint;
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
            string title = $"FLOOR {currentFloor} — {floorGenerator.activeGodTheme.ToString().ToUpper()}";
            if (hudController != null)
            {
                hudController.SetChapterBanner(title);
            }

            if (FloorCurseManager.Instance != null)
            {
                FloorCurseManager.Instance.RollCurseForFloor(currentFloor);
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
            if (CosmicModalUIController.Instance != null)
            {
                CosmicModalUIController.Instance.ShowRunSummary(false, currentFloor, currentRunStarlightEarned, savedStarlight);
                return;
            }
            if (runSummaryPanel != null) runSummaryPanel.SetActive(true);
        }

        private void HandleRunVictory()
        {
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
            DestroyAll<EchoWorldPickup2D>();
            DestroyAll<PixiePickup2D>();
            DestroyAll<ActiveRelicWorldPickup2D>();
            DestroyAll<CosmicChest2D>();
            DestroyAll<ChallengeShrine2D>();
            DestroyAll<FortuneAltar2D>();
            DestroyAll<SoulBrazier2D>();
            DestroyAll<CapsuleWorldPickup2D>();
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
