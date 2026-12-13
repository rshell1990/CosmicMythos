using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Handles 2D island lockdown, enemy wave spawning, light bridge activation,
    /// and notifying Active Relics / Pixies when an encounter is cleared.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class IslandCombatController2D : MonoBehaviour
    {
        public enum RoomState { Idle, LockedInCombat, Cleared }

        [Header("Room Identity & State")]
        public RoomType roomType = RoomType.Standard;
        public Vector2Int gridPos;
        public RoomState currentState = RoomState.Idle;
        public bool isStartingRoom = false;

        [Header("Wave & Enemy Settings")]
        public GameObject[] enemyPrefabs;
        public Transform[] spawnPoints;
        public int totalWaves = 1;
        public float timeBetweenWaves = 1.25f;
        [Range(0f, 1f)] public float championSpawnChance = 0.22f;

        [Header("Lockdown & Clear Rewards")]
        public GameObject[] pillarBarriers;
        public GameObject clearRewardPrefab;
        public Transform rewardSpawnPoint;

        private readonly List<GameObject> _connectedBridges = new List<GameObject>();
        private readonly List<GameObject> _activeEnemies = new List<GameObject>();
        private int _currentWave;
        private CosmicFloorGenerator2D _floorGen;
        private RoomDoorways2D _doorways;

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            _floorGen = FindFirstObjectByType<CosmicFloorGenerator2D>();
            _doorways = GetComponent<RoomDoorways2D>();
        }

        private void Start()
        {
            SetBarriersActive(false);

            bool startsPeaceful = isStartingRoom
                || roomType == RoomType.Start
                || roomType == RoomType.Shop
                || roomType == RoomType.Prayer
                || roomType == RoomType.Relic
                || roomType == RoomType.Secret
                || roomType == RoomType.Sanctum
                || roomType == RoomType.Curse
                || roomType == RoomType.Arcade;

            if (startsPeaceful)
            {
                currentState = RoomState.Cleared;
                SetBridgesActive(true);
            }
        }

        public void RegisterBridge(GameObject bridge)
        {
            if (bridge != null && !_connectedBridges.Contains(bridge))
            {
                _connectedBridges.Add(bridge);
                bridge.SetActive(currentState == RoomState.Cleared);
            }
        }

        public void RegisterSpawnedEnemy(GameObject enemy)
        {
            if (enemy != null && !_activeEnemies.Contains(enemy))
            {
                _activeEnemies.Add(enemy);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (CosmicCamera2D.Instance != null)
            {
                CosmicCamera2D.Instance.SetRoomFocus(transform.position);
            }

            if (_floorGen != null)
            {
                _floorGen.MarkRoomVisited(gridPos);
            }

            if (other.TryGetComponent(out SiblingInventory inv))
            {
                inv.RefreshRoomShieldMantle();
            }

            if (currentState == RoomState.Idle)
            {
                StartCombatEncounter();
            }
        }

        private void StartCombatEncounter()
        {
            if (enemyPrefabs == null || enemyPrefabs.Length == 0 || spawnPoints == null || spawnPoints.Length == 0)
            {
                CompleteRoom();
                return;
            }

            currentState = RoomState.LockedInCombat;
            SetBarriersActive(true);
            SetBridgesActive(false);
            CosmicAudioManager.Instance?.PlayDoor();
            StartCoroutine(SpawnWaveRoutine());
        }

        private IEnumerator SpawnWaveRoutine()
        {
            while (_currentWave < totalWaves)
            {
                _currentWave++;
                SpawnEnemiesForWave();

                while (_activeEnemies.Count > 0)
                {
                    _activeEnemies.RemoveAll(enemy => enemy == null);
                    yield return new WaitForSeconds(0.25f);
                }

                if (_currentWave < totalWaves)
                {
                    yield return new WaitForSeconds(timeBetweenWaves);
                }
            }

            CompleteRoom();
        }

        private void SpawnEnemiesForWave()
        {
            float hpScale = CosmicRunManager.GetScaledStandardEnemyHealthMultiplier();
            int floor = CosmicRunManager.Instance != null ? CosmicRunManager.Instance.currentFloor : 1;
            float effectiveChampChance = Mathf.Min(0.32f, championSpawnChance + Mathf.Max(0, floor - 1) * 0.025f);

            for (int i = 0; i < spawnPoints.Length; i++)
            {
                Transform point = spawnPoints[i];
                if (point == null) continue;

                GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
                if (prefab == null) continue;

                GameObject enemy = Instantiate(prefab, point.position, Quaternion.identity, transform);
                if (hpScale > 1.01f && enemy.TryGetComponent(out CosmicHealth eHp))
                {
                    eHp.maxHealth *= hpScale;
                    eHp.currentHealth = eHp.maxHealth;
                }
                if (roomType == RoomType.Standard && Random.value <= effectiveChampChance)
                {
                    ChampionEnemy2D.ApplyRandomChampion(enemy);
                }
                _activeEnemies.Add(enemy);
            }
        }

        private void CompleteRoom()
        {
            currentState = RoomState.Cleared;
            SetBarriersActive(false);
            SetBridgesActive(true);
            CosmicAudioManager.Instance?.PlayDoor();
            CosmicRunManager.Instance?.RecordRoomCleared();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (player.TryGetComponent(out ActiveRelicHolder activeRelic))
                {
                    activeRelic.OnRoomCleared();
                }
                if (player.TryGetComponent(out PixieHolder pixieHolder))
                {
                    pixieHolder.OnRoomCleared();
                }
                if (player.TryGetComponent(out DevotionThresholdManager devMgr))
                {
                    devMgr.OnRoomCleared();
                }
            }

            if (clearRewardPrefab != null)
            {
                Vector3 dropPos = rewardSpawnPoint != null ? rewardSpawnPoint.position : transform.position;
                Instantiate(clearRewardPrefab, dropPos, Quaternion.identity);
            }
        }

        public void SetCombatDoorsLocked(bool locked)
        {
            SetBarriersActive(locked);
            SetBridgesActive(!locked);
            CosmicAudioManager.Instance?.PlayDoor();
        }

        private void SetBarriersActive(bool active)
        {
            if (_doorways != null)
            {
                _doorways.SetCombatLockdown(active);
                return;
            }

            if (pillarBarriers == null) return;
            for (int i = 0; i < pillarBarriers.Length; i++)
            {
                if (pillarBarriers[i] != null) pillarBarriers[i].SetActive(active);
            }
        }

        private void SetBridgesActive(bool active)
        {
            for (int i = 0; i < _connectedBridges.Count; i++)
            {
                if (_connectedBridges[i] != null) _connectedBridges[i].SetActive(active);
            }
        }
    }
}
