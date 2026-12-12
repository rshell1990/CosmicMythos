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
        [Header("Pact vs Sanctuary Grace (Devil / Angel)")]
        public static int BloodPactsTakenThisRun = 0;
        public bool isSanctuaryGrace = false;
        [Range(0f, 1f)] public float sanctuaryGraceChanceWhenPure = 0.5f;
        public float sanctuaryBonusSoulFire = 20f;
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
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                SiblingInventory inv = player != null ? player.GetComponent<SiblingInventory>() : null;
                List<GodBlessingData> unowned = new List<GodBlessingData>();
                for (int i = 0; i < blessingPool.Count; i++)
                {
                    if (blessingPool[i] != null && (inv == null || !inv.HasBlessing(blessingPool[i])))
                    {
                        unowned.Add(blessingPool[i]);
                    }
                }
                List<GodBlessingData> pickFrom = unowned.Count > 0 ? unowned : blessingPool;
                _offeredBlessing = pickFrom[Random.Range(0, pickFrom.Count)];
            }

            if (BloodPactsTakenThisRun == 0 && Random.value <= sanctuaryGraceChanceWhenPure)
            {
                isSanctuaryGrace = true;
                if (TryGetComponent(out SpriteRenderer sr))
                {
                    sr.color = new Color(0.55f, 0.94f, 1f, 1f);
                }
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
                string prompt = isSanctuaryGrace
                    ? $"[{interactKey}] Sanctuary Grace (FREE): {_offeredBlessing.blessingName} (+{sanctuaryBonusSoulFire:F0} Soul Fire)"
                    : $"[{interactKey}] God Pact: {_offeredBlessing.blessingName} (-{baseLifeCost:F0} Life or {soulFireFallbackCost:F0} Soul Fire)";
                InteractionPromptHUD.Instance?.ShowPrompt(this, prompt);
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

            if (isSanctuaryGrace)
            {
                health.AddSoulFire(sanctuaryBonusSoulFire);
            }
            else if (health.currentHealth > baseLifeCost)
            {
                health.TakeDamage(baseLifeCost, ignoreIFrames: true, bypassSoulFire: true);
                BloodPactsTakenThisRun++;
            }
            else if (health.soulFire >= soulFireFallbackCost)
            {
                health.TakeDamage(soulFireFallbackCost, ignoreIFrames: true, bypassSoulFire: false);
                BloodPactsTakenThisRun++;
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
