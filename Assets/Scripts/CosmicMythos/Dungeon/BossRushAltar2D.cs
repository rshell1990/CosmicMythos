using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Boss Rush Gauntlet Shrine spawned after Floor 2+ Boss clears:
    /// Activating [F] locks the Boss Island for 3 escalating Miniboss waves,
    /// rewarding a 2-Choice Relic Pedestal pair, Void Ash, +25 Starlight, and a Secret Unlock.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BossRushAltar2D : MonoBehaviour
    {
        [Header("Gauntlet Waves")]
        public List<GameObject> bossRushEnemyPrefabs = new List<GameObject>();
        public int totalWaves = 3;
        public float spawnRadius = 3.1f;
        public KeyCode interactKey = KeyCode.F;

        [Header("Rewards")]
        public GameObject relicPedestalPrefab;
        public GameObject voidAshPrefab;
        public int bonusStarlightReward = 25;

        private bool _started;
        private bool _playerInRange;
        private readonly List<GameObject> _activeWaveEnemies = new List<GameObject>();

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (_playerInRange && !_started && Input.GetKeyDown(interactKey))
            {
                BeginBossRush();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            if (!_started)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(
                    this,
                    $"[{interactKey}] Begin Boss Rush ({totalWaves} Waves -> Choice Relics + {bonusStarlightReward} Starlight)"
                );
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void BeginBossRush()
        {
            if (_started || bossRushEnemyPrefabs == null || bossRushEnemyPrefabs.Count == 0) return;
            _started = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);

            if (TryGetComponent(out SpriteRenderer sr)) sr.enabled = false;
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicCamera2D.Instance?.Shake(0.32f, 0.22f);

            CosmicModalUIController.Instance?.ShowPickupBanner("BOSS RUSH AWAKENED", "Survive 3 waves of Astral Minibosses!");
            StartCoroutine(RunGauntletRoutine());
        }

        private IEnumerator RunGauntletRoutine()
        {
            IslandCombatController2D parentRoom = GetComponentInParent<IslandCombatController2D>();
            if (parentRoom != null)
            {
                parentRoom.SetCombatDoorsLocked(true);
            }

            Vector3 arenaCenter = parentRoom != null ? parentRoom.transform.position : transform.position;
            Transform roomParent = parentRoom != null ? parentRoom.transform : transform.parent;

            for (int wave = 1; wave <= totalWaves; wave++)
            {
                _activeWaveEnemies.Clear();
                int enemyCount = wave >= totalWaves ? 3 : 2;
                float angleStep = 360f / enemyCount;

                for (int i = 0; i < enemyCount; i++)
                {
                    float rad = (angleStep * i + wave * 35f) * Mathf.Deg2Rad;
                    Vector3 spawnPos = arenaCenter + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * spawnRadius;
                    GameObject prefab = bossRushEnemyPrefabs[Random.Range(0, bossRushEnemyPrefabs.Count)];
                    if (prefab == null) continue;

                    GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity, roomParent);
                    if (CosmicRunManager.Instance != null && CosmicRunManager.Instance.victoryLapCount > 0 && enemy.TryGetComponent(out CosmicHealth eHp))
                    {
                        eHp.maxHealth *= CosmicRunManager.Instance.EnemyHealthLoopMultiplier;
                        eHp.currentHealth = eHp.maxHealth;
                    }
                    _activeWaveEnemies.Add(enemy);
                }

                CosmicVFXSpawner.Instance?.SpawnBurst(arenaCenter, new Color(1f, 0.48f, 0.35f), 16, 6f, 0.38f, 0.28f);

                while (_activeWaveEnemies.Count > 0)
                {
                    _activeWaveEnemies.RemoveAll(e => e == null);
                    yield return new WaitForSeconds(0.25f);
                }

                if (wave < totalWaves)
                {
                    CosmicModalUIController.Instance?.ShowPickupBanner($"BOSS RUSH WAVE {wave}/{totalWaves} CLEARED", "Next wave manifesting...");
                    yield return new WaitForSeconds(1.25f);
                }
            }

            CompleteBossRush(parentRoom, arenaCenter, roomParent);
        }

        private void CompleteBossRush(IslandCombatController2D parentRoom, Vector3 center, Transform roomParent)
        {
            if (parentRoom != null)
            {
                parentRoom.SetCombatDoorsLocked(false);
            }

            CosmicAudioManager.Instance?.PlayVictory();
            CosmicRunManager.Instance?.AddStarlight(bonusStarlightReward);
            CosmicUnlockTracker.TryUnlock(CosmicUnlockId.BossRushConqueror);

            if (relicPedestalPrefab != null)
            {
                GameObject leftObj = Instantiate(relicPedestalPrefab, center + Vector3.left * 1.15f, Quaternion.identity, roomParent);
                GameObject rightObj = Instantiate(relicPedestalPrefab, center + Vector3.right * 1.15f, Quaternion.identity, roomParent);
                if (leftObj.TryGetComponent(out RelicWorldPickup2D leftP) && rightObj.TryGetComponent(out RelicWorldPickup2D rightP))
                {
                    leftP.suppressBonusChoiceSpawn = true;
                    rightP.suppressBonusChoiceSpawn = true;
                    leftP.linkedChoices.Add(rightP);
                    rightP.linkedChoices.Add(leftP);
                }
            }

            if (voidAshPrefab != null)
            {
                Instantiate(voidAshPrefab, center + Vector3.up * 0.9f, Quaternion.identity, roomParent);
            }

            CosmicModalUIController.Instance?.ShowPickupBanner(
                "BOSS RUSH CONQUERED!",
                $"Choose 1 of 2 Relics and claim +{bonusStarlightReward} Starlight!"
            );
            Destroy(gameObject);
        }
    }
}
