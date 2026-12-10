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
        public float spikeDamage = 10f;
        public KeyCode openKey = KeyCode.F;

        [Header("Loot Pools")]
        public List<GameObject> pickupLootPool = new List<GameObject>();
        public int pickupSpawnCount = 2;
        public GameObject optionalRelicPedestalPrefab;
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
                    : (requiresAstralKey ? $"[{openKey}] Unlock Golden Chest (1 Astral Key)" : $"[{openKey}] Open Cosmic Chest");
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
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(1f, 0.85f, 0.25f));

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
    }
}
