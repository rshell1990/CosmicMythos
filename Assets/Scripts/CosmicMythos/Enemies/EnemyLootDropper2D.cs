using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Drops Cosmic Dust, Astral Keys, Shatter Sparks, or Death Burst VFX when an enemy dies.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class EnemyLootDropper2D : MonoBehaviour
    {
        [Header("Drop Prefabs")]
        public GameObject cosmicDustPickupPrefab;
        public GameObject astralKeyPickupPrefab;
        public GameObject shatterSparkPickupPrefab;
        public GameObject soulFirePickupPrefab;
        public GameObject heartPickupPrefab;
        public GameObject capsulePickupPrefab;
        public GameObject deathBurstVFXPrefab;

        [Header("Drop Chances")]
        [Range(0f, 1f)] public float dustDropChance = 0.65f;
        [Range(0f, 1f)] public float keyDropChance = 0.12f;
        [Range(0f, 1f)] public float sparkDropChance = 0.12f;
        [Range(0f, 1f)] public float soulFireDropChance = 0.15f;
        [Range(0f, 1f)] public float heartDropChance = 0.18f;
        [Range(0f, 1f)] public float capsuleDropChance = 0.08f;

        private void Awake()
        {
            GetComponent<CosmicHealth>().onDeath.AddListener(HandleDeathLoot);
        }

        private void HandleDeathLoot()
        {
            CosmicRunManager.Instance?.RecordEnemyDefeated();

            if (deathBurstVFXPrefab != null)
            {
                Instantiate(deathBurstVFXPrefab, transform.position, Quaternion.identity);
            }

            float boost = 1f;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && player.TryGetComponent(out PixieHolder pixie) && pixie.HasDropRateBoost())
            {
                boost = 1.45f;
            }

            if (cosmicDustPickupPrefab != null && Random.value <= dustDropChance * boost)
            {
                SpawnWithJitter(cosmicDustPickupPrefab);
            }

            if (astralKeyPickupPrefab != null && Random.value <= keyDropChance * boost)
            {
                SpawnWithJitter(astralKeyPickupPrefab);
            }
            else if (shatterSparkPickupPrefab != null && Random.value <= sparkDropChance * boost)
            {
                SpawnWithJitter(shatterSparkPickupPrefab);
            }

            if (soulFirePickupPrefab != null && Random.value <= soulFireDropChance * boost)
            {
                SpawnWithJitter(soulFirePickupPrefab);
            }
            else if (heartPickupPrefab != null && Random.value <= heartDropChance * boost)
            {
                SpawnWithJitter(heartPickupPrefab);
            }

            if (capsulePickupPrefab != null && Random.value <= capsuleDropChance * boost)
            {
                SpawnWithJitter(capsulePickupPrefab);
            }
        }

        private void SpawnWithJitter(GameObject prefab)
        {
            Vector2 offset = Random.insideUnitCircle * 0.45f;
            Instantiate(prefab, (Vector2)transform.position + offset, Quaternion.identity, transform.parent);
        }
    }
}
