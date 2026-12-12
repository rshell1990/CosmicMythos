using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Spawns Boss clear rewards (Hymn Draft Chest + Relic Pedestal + 2D Ascension Portal).
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class FloorBossPortal2D : MonoBehaviour
    {
        [Header("Guaranteed Boss Clear Drops")]
        public GameObject hymnDraftChestPrefab;
        public GameObject bossRelicPedestalPrefab;
        public GameObject ascensionPortalPrefab;

        [Header("Optional God Pact Shrine (Devil/Angel Deal)")]
        public GameObject godShrineDealPrefab;
        [Range(0f, 1f)] public float basePactChance = 0.55f;

        [Header("Optional Boss Rush Gauntlet (Floor 2+)")]
        public GameObject bossRushAltarPrefab;
        public int minFloorForBossRush = 2;

        [Header("Meta-Currency Drop")]
        public int starlightReward = 15;

        private CosmicHealth _bossHealth;

        private void Awake()
        {
            _bossHealth = GetComponent<CosmicHealth>();
            _bossHealth.onDeath.AddListener(HandleBossDefeated);
        }

        private void HandleBossDefeated()
        {
            Vector3 center = transform.position;

            if (hymnDraftChestPrefab != null)
            {
                Instantiate(hymnDraftChestPrefab, center + Vector3.left * 2.5f, Quaternion.identity, transform.parent);
            }

            if (bossRelicPedestalPrefab != null)
            {
                if (SiblingInventory.HasBonusChoiceActive)
                {
                    GameObject leftObj = Instantiate(bossRelicPedestalPrefab, center + Vector3.right * 1.9f + Vector3.up * 0.65f, Quaternion.identity, transform.parent);
                    GameObject rightObj = Instantiate(bossRelicPedestalPrefab, center + Vector3.right * 3.3f - Vector3.up * 0.65f, Quaternion.identity, transform.parent);
                    if (leftObj.TryGetComponent(out RelicWorldPickup2D leftP) && rightObj.TryGetComponent(out RelicWorldPickup2D rightP))
                    {
                        leftP.suppressBonusChoiceSpawn = true;
                        rightP.suppressBonusChoiceSpawn = true;
                        leftP.linkedChoices.Add(rightP);
                        rightP.linkedChoices.Add(leftP);
                    }
                }
                else
                {
                    Instantiate(bossRelicPedestalPrefab, center + Vector3.right * 2.5f, Quaternion.identity, transform.parent);
                }
            }

            if (ascensionPortalPrefab != null)
            {
                Instantiate(ascensionPortalPrefab, center + Vector3.up * 3f, Quaternion.identity, transform.parent);
            }

            int currentFloor = CosmicRunManager.Instance != null ? CosmicRunManager.Instance.currentFloor : 1;
            if (bossRushAltarPrefab != null && currentFloor >= minFloorForBossRush)
            {
                Instantiate(bossRushAltarPrefab, center + Vector3.up * 1.35f, Quaternion.identity, transform.parent);
            }

            if (godShrineDealPrefab != null)
            {
                float chance = basePactChance;
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null && player.TryGetComponent(out CosmicHealth hp) && hp.soulFire > 0f)
                {
                    chance = 1f;
                }
                if (Random.value <= chance)
                {
                    Instantiate(godShrineDealPrefab, center + Vector3.down * 2.1f, Quaternion.identity, transform.parent);
                }
            }

            if (CosmicRunManager.Instance != null)
            {
                CosmicRunManager.Instance.AddStarlight(starlightReward);
            }

            CosmicUnlockTracker.TryUnlock(CosmicUnlockId.FirstBossSlain);
        }
    }
}
