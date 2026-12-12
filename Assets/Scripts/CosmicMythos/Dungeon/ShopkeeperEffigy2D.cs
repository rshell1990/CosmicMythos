using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style petrified Shopkeeper / Cosmic Husk placed in Shops and Secret Rooms.
    /// Shattering it with a Shatter Spark (bomb) drops Dust, Keys, or Void Ash.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShopkeeperEffigy2D : MonoBehaviour
    {
        [Header("Bomb Payout Loot")]
        public List<GameObject> lootDropPrefabs = new List<GameObject>();
        public GameObject guaranteedDustPrefab;
        public GameObject voidAshPrefab;
        public int minDrops = 2;
        public int maxDrops = 4;
        [Range(0f, 1f)] public float voidAshBonusChance = 0.35f;

        private bool _shattered;

        public void Shatter()
        {
            if (_shattered) return;
            _shattered = true;

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.75f, 0.72f, 0.85f), 14, 4.8f, 0.35f, 0.22f);

            int count = Random.Range(minDrops, maxDrops + 1);
            for (int i = 0; i < count; i++)
            {
                GameObject prefab = lootDropPrefabs.Count > 0
                    ? lootDropPrefabs[Random.Range(0, lootDropPrefabs.Count)]
                    : guaranteedDustPrefab;

                if (prefab != null)
                {
                    Vector3 offset = (Vector3)(Random.insideUnitCircle.normalized * Random.Range(0.45f, 0.95f));
                    Instantiate(prefab, transform.position + offset, Quaternion.identity, transform.parent);
                }
            }

            if (voidAshPrefab != null && Random.value <= voidAshBonusChance)
            {
                Vector3 offset = (Vector3)(Random.insideUnitCircle * 0.6f);
                Instantiate(voidAshPrefab, transform.position + offset, Quaternion.identity, transform.parent);
            }

            Destroy(gameObject);
        }
    }
}
