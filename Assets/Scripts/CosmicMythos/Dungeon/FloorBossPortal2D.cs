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
                Instantiate(hymnDraftChestPrefab, center + Vector3.left * 2.5f, Quaternion.identity);
            }

            if (bossRelicPedestalPrefab != null)
            {
                Instantiate(bossRelicPedestalPrefab, center + Vector3.right * 2.5f, Quaternion.identity);
            }

            if (ascensionPortalPrefab != null)
            {
                Instantiate(ascensionPortalPrefab, center + Vector3.up * 3f, Quaternion.identity);
            }

            if (CosmicRunManager.Instance != null)
            {
                CosmicRunManager.Instance.AddStarlight(starlightReward);
            }
        }
    }
}
