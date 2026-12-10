using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Coin Beggar NPC ("Wandering Remnant"):
    /// Accepts Cosmic Dust offerings via [F] for supply drops (Hearts, Soul Fire, Keys, Sparks, Echoes)
    /// and ascends after several offerings, leaving behind a Relic pedestal.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DustBeggarNPC2D : MonoBehaviour
    {
        [Header("Offering Settings")]
        public int dustCostPerOffer = 3;
        public int minDonationsForRelic = 4;
        public int maxDonationsForRelic = 6;
        [Range(0f, 1f)] public float supplyDropChance = 0.45f;
        public KeyCode interactKey = KeyCode.F;

        [Header("Reward Pools")]
        public List<GameObject> supplyPickupPrefabs = new List<GameObject>();
        public GameObject relicPickupPrefab;
        public List<EmotionItemData> payoutRelicPool = new List<EmotionItemData>();

        private int _donationsGiven;
        private int _targetDonations;
        private bool _hasPaidOut;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            _targetDonations = Random.Range(minDonationsForRelic, maxDonationsForRelic + 1);
        }

        private void Update()
        {
            if (_playerInRange && !_hasPaidOut && Input.GetKeyDown(interactKey))
            {
                OfferDust();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = true;
            _playerObj = other.gameObject;
            RefreshPrompt();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        private void RefreshPrompt()
        {
            if (_hasPaidOut)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
                return;
            }

            InteractionPromptHUD.Instance?.ShowPrompt(
                this,
                $"[{interactKey}] Offer {dustCostPerOffer} Dust to Remnant"
            );
        }

        public void OfferDust()
        {
            if (_hasPaidOut || _playerObj == null) return;

            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || !wallet.TrySpendDust(dustCostPerOffer))
            {
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Not Enough Cosmic Dust",
                    $"You need {dustCostPerOffer} Dust to feed the Wandering Remnant."
                );
                return;
            }

            _donationsGiven++;
            CosmicAudioManager.Instance?.PlayPickup();
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.65f, 0.9f, 1f));

            if (_donationsGiven >= _targetDonations && relicPickupPrefab != null)
            {
                AscendWithRelic();
                return;
            }

            if (supplyPickupPrefabs != null && supplyPickupPrefabs.Count > 0 && Random.value <= supplyDropChance)
            {
                GameObject dropPrefab = supplyPickupPrefabs[Random.Range(0, supplyPickupPrefabs.Count)];
                if (dropPrefab != null)
                {
                    Vector2 scatter = Random.insideUnitCircle.normalized * 1.1f;
                    Instantiate(dropPrefab, transform.position + (Vector3)scatter, Quaternion.identity, transform.parent);
                }
            }
        }

        private void AscendWithRelic()
        {
            _hasPaidOut = true;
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
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.85f, 0.95f, 1f), 16, 5f, 0.45f, 0.32f);
            CosmicModalUIController.Instance?.ShowPickupBanner(
                "Remnant's Gratitude",
                "The Wandering Remnant ascends and leaves behind a Relic!"
            );

            Destroy(gameObject, 0.15f);
        }
    }
}
