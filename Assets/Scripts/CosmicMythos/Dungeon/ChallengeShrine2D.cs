using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Challenge Room / Pillar Trial Shrine:
    /// Pressing [F] seals the room and spawns bonus waves of enemies.
    /// Clearing all waves unseals the room and drops a high-tier chest or Relic reward.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ChallengeShrine2D : MonoBehaviour
    {
        [Header("Challenge Waves")]
        public int totalWaves = 2;
        public int enemiesPerWave = 3;
        public List<GameObject> enemyPrefabs = new List<GameObject>();
        public KeyCode interactKey = KeyCode.F;

        [Header("Completion Reward")]
        public GameObject rewardPrefab;
        public int bonusDustReward = 8;

        private bool _activated;
        private bool _completed;
        private bool _playerInRange;
        private IslandCombatController2D _room;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _room = GetComponentInParent<IslandCombatController2D>();
        }

        private void Update()
        {
            if (_playerInRange && !_activated && !_completed && Input.GetKeyDown(interactKey))
            {
                if (_room == null || _room.currentState != IslandCombatController2D.RoomState.LockedInCombat)
                {
                    StartChallenge();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = true;
            _playerObj = other.gameObject;
            if (!_activated && !_completed)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(
                    this,
                    $"[{interactKey}] Begin Pillar Trial ({totalWaves} Waves -> Treasure)"
                );
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void StartChallenge()
        {
            if (_activated || _completed || enemyPrefabs == null || enemyPrefabs.Count == 0) return;

            _activated = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicModalUIController.Instance?.ShowPickupBanner(
                "Pillar Trial Initiated",
                "Survive the waves to claim the Mother's cache!"
            );

            StartCoroutine(ChallengeRoutine());
        }

        private IEnumerator ChallengeRoutine()
        {
            if (_room != null) _room.SetCombatDoorsLocked(true);

            Vector3 roomCenter = _room != null ? _room.transform.position : transform.position;
            Vector3[] offsets =
            {
                new Vector3(-2.3f, 1.5f, 0f),
                new Vector3(2.3f, 1.5f, 0f),
                new Vector3(2.3f, -1.5f, 0f),
                new Vector3(-2.3f, -1.5f, 0f)
            };

            List<GameObject> activeWave = new List<GameObject>();
            for (int w = 0; w < totalWaves; w++)
            {
                activeWave.Clear();
                for (int e = 0; e < enemiesPerWave; e++)
                {
                    GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
                    if (prefab == null) continue;

                    Vector3 spawnPos = roomCenter + offsets[e % offsets.Length];
                    GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity, transform.parent);
                    if (w == totalWaves - 1 && e == 0)
                    {
                        ChampionEnemy2D.ApplyRandomChampion(enemy);
                    }
                    activeWave.Add(enemy);
                }

                while (activeWave.Count > 0)
                {
                    activeWave.RemoveAll(item => item == null);
                    yield return new WaitForSeconds(0.25f);
                }

                if (w < totalWaves - 1)
                {
                    yield return new WaitForSeconds(0.9f);
                }
            }

            FinishChallenge();
        }

        private void FinishChallenge()
        {
            _completed = true;
            if (_room != null) _room.SetCombatDoorsLocked(false);

            if (_playerObj != null)
            {
                if (_playerObj.TryGetComponent(out ActiveRelicHolder active)) active.OnRoomCleared();
                if (_playerObj.TryGetComponent(out RunCurrencyWallet wallet)) wallet.AddDust(bonusDustReward);
            }

            if (rewardPrefab != null)
            {
                Instantiate(rewardPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity, transform.parent);
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.88f, 0.35f), 18, 5.5f, 0.45f, 0.32f);
            CosmicModalUIController.Instance?.ShowPickupBanner("Trial Conquered", $"Earned +{bonusDustReward} Dust & Trial Cache!");
            Destroy(gameObject, 0.15f);
        }
    }
}
