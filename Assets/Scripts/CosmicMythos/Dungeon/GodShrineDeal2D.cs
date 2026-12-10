using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Post-Boss God Pact Shrine (Isaac Devil/Angel Deal equivalent):
    /// Offers a powerful GodBlessingData in exchange for sacrificing base Life
    /// (or Soul Fire if base Life is too low).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class GodShrineDeal2D : MonoBehaviour
    {
        [Header("Pact Cost")]
        public float baseLifeCost = 20f;
        public float soulFireFallbackCost = 30f;
        public KeyCode interactKey = KeyCode.F;

        [Header("Blessing Offer")]
        public GodBlessingData fixedBlessing;
        public List<GodBlessingData> blessingPool = new List<GodBlessingData>();

        private GodBlessingData _offeredBlessing;
        private bool _claimed;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        private void Start()
        {
            if (fixedBlessing != null)
            {
                _offeredBlessing = fixedBlessing;
            }
            else if (blessingPool != null && blessingPool.Count > 0)
            {
                _offeredBlessing = blessingPool[Random.Range(0, blessingPool.Count)];
            }
        }

        private void Update()
        {
            if (_playerInRange && !_claimed && Input.GetKeyDown(interactKey))
            {
                AttemptPact();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = true;
            _playerObj = other.gameObject;
            if (!_claimed && _offeredBlessing != null)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(
                    this,
                    $"[{interactKey}] God Pact: {_offeredBlessing.blessingName} (-{baseLifeCost:F0} Life or {soulFireFallbackCost:F0} Soul Fire)"
                );
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void AttemptPact()
        {
            if (_claimed || _playerObj == null || _offeredBlessing == null) return;

            CosmicHealth health = _playerObj.GetComponent<CosmicHealth>();
            SiblingInventory inv = _playerObj.GetComponent<SiblingInventory>();
            if (health == null || inv == null) return;

            if (health.currentHealth > baseLifeCost)
            {
                health.TakeDamage(baseLifeCost, ignoreIFrames: true, bypassSoulFire: true);
            }
            else if (health.soulFire >= soulFireFallbackCost)
            {
                health.TakeDamage(soulFireFallbackCost, ignoreIFrames: true, bypassSoulFire: false);
            }
            else
            {
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Insufficient Tribute",
                    "You lack enough Life or Soul Fire for this God Pact."
                );
                return;
            }

            _claimed = true;
            inv.AddBlessing(_offeredBlessing);

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.85f, 0.35f), 16, 5.2f, 0.45f, 0.32f);
            InteractionPromptHUD.Instance?.HidePrompt(this);
            Destroy(gameObject);
        }
    }
}
