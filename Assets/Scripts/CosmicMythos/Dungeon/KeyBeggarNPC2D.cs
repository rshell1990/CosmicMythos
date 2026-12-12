using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Key Master Beggar NPC ("Warden of Keys"):
    /// Accepts 1 Astral Key via [F] to drop Chests or Consumables,
    /// ascending with a guaranteed Relic pedestal after 3-5 offerings.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class KeyBeggarNPC2D : MonoBehaviour
    {
        [Header("Key Offerings")]
        public int keysPerOffer = 1;
        public int minKeysForRelic = 3;
        public int maxKeysForRelic = 5;
        [Range(0f, 1f)] public float supplyDropChance = 0.6f;
        public KeyCode interactKey = KeyCode.F;

        [Header("Rewards")]
        public List<GameObject> supplyPrefabs = new List<GameObject>();
        public GameObject relicPickupPrefab;
        public List<EmotionItemData> payoutRelicPool = new List<EmotionItemData>();

        private int _keysGiven;
        private int _targetKeys;
        private bool _paidOut;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _targetKeys = Random.Range(minKeysForRelic, maxKeysForRelic + 1);
        }

        private void Update()
        {
            if (_playerInRange && !_paidOut && Input.GetKeyDown(interactKey))
            {
                OfferKey();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;
            if (!_paidOut)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Offer {keysPerOffer} Astral Key to Warden");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void OfferKey()
        {
            if (_paidOut || _playerObj == null) return;

            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || wallet.astralKeys < keysPerOffer)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Astral Key Needed",
                    "The Warden of Keys demands an Astral Key."
                );
                return;
            }

            for (int i = 0; i < keysPerOffer; i++) wallet.TryUseKey();
            _keysGiven++;

            CosmicAudioManager.Instance?.PlayPickup();
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(1f, 0.85f, 0.35f));

            if (_keysGiven >= _targetKeys && relicPickupPrefab != null)
            {
                AscendWithRelic();
                return;
            }

            if (supplyPrefabs != null && supplyPrefabs.Count > 0 && Random.value <= supplyDropChance)
            {
                GameObject drop = supplyPrefabs[Random.Range(0, supplyPrefabs.Count)];
                if (drop != null)
                {
                    Vector2 scatter = Random.insideUnitCircle.normalized * 1.15f;
                    Instantiate(drop, transform.position + (Vector3)scatter, Quaternion.identity, transform.parent);
                }
            }
        }

        private void AscendWithRelic()
        {
            _paidOut = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);

            GameObject ped = Instantiate(relicPickupPrefab, transform.position + Vector3.up * 0.25f, Quaternion.identity, transform.parent);
            if (ped.TryGetComponent(out RelicWorldPickup2D pickup))
            {
                pickup.requiresAstralKey = false;
                if (payoutRelicPool != null && payoutRelicPool.Count > 0)
                {
                    pickup.randomRelicPool = new List<EmotionItemData>(payoutRelicPool);
                }
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.88f, 0.4f), 16, 5f, 0.45f, 0.32f);
            CosmicModalUIController.Instance?.ShowPickupBanner(
                "Warden's Vault Opened",
                "The Warden ascends, leaving a Relic pedestal!"
            );
            Destroy(gameObject, 0.15f);
        }
    }
}
