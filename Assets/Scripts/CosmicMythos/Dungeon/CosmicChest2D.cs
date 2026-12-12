using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style loot chest (Free Stone Chest or Key-Locked Golden Chest).
    /// Bursts open into pickups and/or a Relic pedestal when interacted with [F].
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CosmicChest2D : MonoBehaviour
    {
        [Header("Chest Rules")]
        public bool requiresAstralKey = true;
        public bool isSpikedChest = false;
        public bool isCrimsonChest = false;
        public float spikeDamage = 10f;
        public KeyCode openKey = KeyCode.F;

        [Header("Loot Pools")]
        public List<GameObject> pickupLootPool = new List<GameObject>();
        public int pickupSpawnCount = 2;
        public GameObject optionalRelicPedestalPrefab;
        public GameObject voidAshPrefab;
        public GameObject soulFirePrefab;
        public GameObject enemyAmbushPrefab;
        [Range(0f, 1f)] public float relicDropChance = 0.45f;

        private bool _isOpened;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (_playerInRange && !_isOpened && Input.GetKeyDown(openKey))
            {
                TryOpenChest();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;

            if (!_isOpened)
            {
                string label = isSpikedChest
                    ? $"[{openKey}] Open Mimic Chest (-{spikeDamage:F0} Life)"
                    : (isCrimsonChest
                        ? $"[{openKey}] Open Crimson Pact Chest"
                        : (requiresAstralKey ? $"[{openKey}] Unlock Golden Chest (1 Astral Key)" : $"[{openKey}] Open Cosmic Chest"));
                InteractionPromptHUD.Instance?.ShowPrompt(this, label);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void TryOpenChest()
        {
            if (_isOpened || _playerObj == null) return;

            if (isSpikedChest)
            {
                if (_playerObj.TryGetComponent(out CosmicHealth playerHealth))
                {
                    playerHealth.TakeDamage(spikeDamage, ignoreIFrames: false);
                }
            }
            else if (requiresAstralKey)
            {
                RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
                if (wallet == null || !wallet.TryUseKey()) return;
            }

            _isOpened = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);
            CosmicAudioManager.Instance?.PlayPickup();
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, isCrimsonChest ? new Color(0.88f, 0.18f, 0.35f) : new Color(1f, 0.85f, 0.25f));

            if (isCrimsonChest)
            {
                ResolveCrimsonChest();
                Destroy(gameObject);
                return;
            }

            int count = isSpikedChest ? pickupSpawnCount + 2 : pickupSpawnCount;
            if (optionalRelicPedestalPrefab != null && Random.value <= relicDropChance)
            {
                Instantiate(optionalRelicPedestalPrefab, transform.position, Quaternion.identity);
            }
            else if (pickupLootPool != null && pickupLootPool.Count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    GameObject prefab = pickupLootPool[Random.Range(0, pickupLootPool.Count)];
                    if (prefab == null) continue;
                    Vector2 offset = Random.insideUnitCircle.normalized * 0.65f;
                    Instantiate(prefab, (Vector2)transform.position + offset, Quaternion.identity);
                }
            }

            Destroy(gameObject);
        }

        private void ResolveCrimsonChest()
        {
            float roll = Random.value;
            if (roll < 0.3f)
            {
                if (voidAshPrefab != null) Instantiate(voidAshPrefab, transform.position + Vector3.left * 0.45f, Quaternion.identity);
                if (soulFirePrefab != null) Instantiate(soulFirePrefab, transform.position + Vector3.right * 0.45f, Quaternion.identity);
                CosmicModalUIController.Instance?.ShowPickupBanner("Crimson Pact Chest", "Revealed Void Ash & Soul Fire!");
            }
            else if (roll < 0.55f && optionalRelicPedestalPrefab != null)
            {
                Instantiate(optionalRelicPedestalPrefab, transform.position, Quaternion.identity);
                CosmicModalUIController.Instance?.ShowPickupBanner("Crimson Pact Chest", "A Relic emerges from the crimson void!");
            }
            else if (roll < 0.78f && TeleportPlayerToPrayerRoom())
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("CRIMSON TELEPORT!", "Pulled straight into the Prayer Sanctuary!");
            }
            else if (enemyAmbushPrefab != null)
            {
                Instantiate(enemyAmbushPrefab, transform.position + Vector3.left * 0.9f, Quaternion.identity, transform.parent);
                Instantiate(enemyAmbushPrefab, transform.position + Vector3.right * 0.9f, Quaternion.identity, transform.parent);
                CosmicModalUIController.Instance?.ShowPickupBanner("Crimson Ambush!", "Two Void Chasers sprang from the chest!");
            }
        }

        private bool TeleportPlayerToPrayerRoom()
        {
            if (_playerObj == null) return false;
            IslandCombatController2D[] rooms = FindObjectsByType<IslandCombatController2D>(FindObjectsSortMode.None);
            for (int i = 0; i < rooms.Length; i++)
            {
                if (rooms[i].roomType == RoomType.Prayer)
                {
                    Vector2 dest = rooms[i].transform.position;
                    if (_playerObj.TryGetComponent(out Rigidbody2D rb)) rb.position = dest;
                    else _playerObj.transform.position = dest;
                    return true;
                }
            }
            return false;
        }
    }
}
