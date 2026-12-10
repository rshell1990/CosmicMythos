using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Blood Donation Machine ("Crimson Tithe Altar"):
    /// Lets the player sacrifice base Life (bypassing Soul Fire and i-frames)
    /// for Cosmic Dust payouts and a chance to pay out a bonus Relic pedestal.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BloodBankMachine2D : MonoBehaviour
    {
        [Header("Tithe Settings")]
        public float healthCost = 15f;
        public bool allowLethalDonation = false;
        public int maxUses = 5;
        public KeyCode interactKey = KeyCode.F;

        [Header("Rewards")]
        public int minDustReward = 3;
        public int maxDustReward = 7;
        [Range(0f, 1f)] public float relicJackpotChance = 0.2f;
        public GameObject relicPickupPrefab;
        public List<EmotionItemData> jackpotRelicPool = new List<EmotionItemData>();

        private int _usesRemaining;
        private bool _playerInRange;
        private GameObject _playerObj;

        void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            _usesRemaining = maxUses;
        }

        void Update()
        {
            if (_playerInRange && _usesRemaining > 0 && Input.GetKeyDown(interactKey))
            {
                AttemptDonation();
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = true;
            _playerObj = other.gameObject;
            RefreshPrompt();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        private void RefreshPrompt()
        {
            if (_usesRemaining <= 0)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
                return;
            }

            InteractionPromptHUD.Instance?.ShowPrompt(
                this,
                $"[{interactKey}] Tithe {healthCost:F0} Life -> Cosmic Dust ({_usesRemaining} left)"
            );
        }

        public void AttemptDonation()
        {
            if (_playerObj == null || _usesRemaining <= 0) return;

            CosmicHealth health = _playerObj.GetComponent<CosmicHealth>();
            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (health == null || wallet == null) return;

            if (!allowLethalDonation && health.currentHealth <= healthCost)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Insufficient Life",
                    "You cannot tithe your final spark of Life."
                );
                return;
            }

            // Sacrifice base HP directly, leaving Soul Fire intact (Isaac Blood Bank rules)
            health.TakeDamage(healthCost, ignoreIFrames: true, bypassSoulFire: true);
            _usesRemaining--;

            int dustGained = Random.Range(minDustReward, maxDustReward + 1);
            wallet.AddDust(dustGained);

            if (CosmicAudioManager.Instance != null)
            {
                CosmicAudioManager.Instance.PlayPickup();
            }
            if (CosmicVFXSpawner.Instance != null)
            {
                CosmicVFXSpawner.Instance.SpawnBurst(transform.position, new Color(0.95f, 0.25f, 0.35f), 10, 4.2f, 0.35f, 0.28f);
            }

            bool hitJackpot = _usesRemaining == 0 || Random.value <= relicJackpotChance;
            if (hitJackpot && relicPickupPrefab != null)
            {
                SpawnJackpotRelic();
                _usesRemaining = 0;
                InteractionPromptHUD.Instance?.HidePrompt(this);
                Destroy(gameObject, 0.15f);
                return;
            }

            RefreshPrompt();
        }

        private void SpawnJackpotRelic()
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.4f;
            GameObject drop = Instantiate(relicPickupPrefab, spawnPos, Quaternion.identity, transform.parent);
            if (drop.TryGetComponent(out RelicWorldPickup2D pickup))
            {
                pickup.requiresAstralKey = false;
                if (jackpotRelicPool != null && jackpotRelicPool.Count > 0)
                {
                    pickup.randomRelicPool = new List<EmotionItemData>(jackpotRelicPool);
                }
            }

            CosmicModalUIController.Instance?.ShowPickupBanner(
                "Crimson Tithe Fulfilled",
                "The altar fractures, revealing a Relic of the Mother."
            );
        }
    }
}
