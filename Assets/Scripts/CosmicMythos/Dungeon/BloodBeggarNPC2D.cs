using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Demon Beggar ("Crimson Mendicant"):
    /// Accepts 10 Base Life per [F] offering (bypassing Soul Fire) for random Soul/Void/Capsule drops,
    /// ascending with a guaranteed Relic Pedestal after 3-5 blood tributes.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BloodBeggarNPC2D : MonoBehaviour
    {
        [Header("Blood Offerings")]
        public float lifeCostPerOffer = 10f;
        public int minOffersForRelic = 3;
        public int maxOffersForRelic = 5;
        [Range(0f, 1f)] public float supplyDropChance = 0.48f;
        public KeyCode interactKey = KeyCode.F;

        [Header("Rewards")]
        public List<GameObject> supplyPrefabs = new List<GameObject>();
        public GameObject relicPickupPrefab;
        public List<EmotionItemData> payoutRelicPool = new List<EmotionItemData>();

        private int _offersGiven;
        private int _targetOffers;
        private bool _paidOut;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _targetOffers = Random.Range(minOffersForRelic, maxOffersForRelic + 1);
        }

        private void Update()
        {
            if (_playerInRange && !_paidOut && Input.GetKeyDown(interactKey))
            {
                OfferBlood();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;

            if (!_paidOut)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(
                    this,
                    $"[{interactKey}] Crimson Mendicant: Offer {lifeCostPerOffer:F0} Base Life ({_offersGiven}/?)"
                );
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void OfferBlood()
        {
            if (_paidOut || _playerObj == null) return;
            if (!_playerObj.TryGetComponent(out CosmicHealth health) || health.currentHealth <= lifeCostPerOffer)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("Crimson Mendicant", "Your Base Life is too low for a blood tribute.");
                return;
            }

            health.TakeDamage(lifeCostPerOffer, ignoreIFrames: true, bypassSoulFire: true);
            _offersGiven++;

            if (_offersGiven >= _targetOffers)
            {
                AscendWithRelic();
                return;
            }

            if (supplyPrefabs.Count > 0 && Random.value <= supplyDropChance)
            {
                GameObject drop = supplyPrefabs[Random.Range(0, supplyPrefabs.Count)];
                if (drop != null)
                {
                    Vector2 offset = Random.insideUnitCircle.normalized * 0.9f;
                    Instantiate(drop, (Vector2)transform.position + offset, Quaternion.identity, transform.parent);
                }
            }
            else
            {
                CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.95f, 0.22f, 0.32f));
            }
        }

        private void AscendWithRelic()
        {
            _paidOut = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);

            if (relicPickupPrefab != null)
            {
                GameObject ped = Instantiate(relicPickupPrefab, transform.position, Quaternion.identity, transform.parent);
                if (ped.TryGetComponent(out RelicWorldPickup2D pickup))
                {
                    pickup.requiresAstralKey = false;
                    if (payoutRelicPool != null && payoutRelicPool.Count > 0)
                    {
                        pickup.fixedRelic = null;
                        pickup.randomRelicPool = new List<EmotionItemData>(payoutRelicPool);
                    }
                }
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.95f, 0.25f, 0.35f), 18, 5.5f, 0.42f, 0.3f);
            CosmicModalUIController.Instance?.ShowPickupBanner("Crimson Mendicant Ascended", "Your blood sacrifice forged a Cosmic Relic!");
            Destroy(gameObject);
        }
    }
}
