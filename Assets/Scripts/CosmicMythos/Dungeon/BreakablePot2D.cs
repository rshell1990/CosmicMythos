using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style tear-breakable cosmic crystal/urn obstacle.
    /// Breaks after taking hits from player tears or Shatter Sparks, optionally dropping loot.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BreakablePot2D : MonoBehaviour
    {
        public int hitsToBreak = 2;
        public GameObject dropPrefab;
        [Range(0f, 1f)] public float dropChance = 0.35f;

        private bool _broken;

        private void Awake()
        {
            gameObject.tag = "Environment";
        }

        public void TakeTearHit()
        {
            if (_broken) return;
            hitsToBreak--;

            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.65f, 0.85f, 1f));

            if (hitsToBreak <= 0)
            {
                BreakNow();
            }
        }

        public void BreakNow()
        {
            if (_broken) return;
            _broken = true;

            CosmicAudioManager.Instance?.PlayHit();
            CosmicVFXSpawner.Instance?.SpawnTearSplash(transform.position, new Color(0.75f, 0.9f, 1f));

            if (dropPrefab != null && Random.value <= dropChance)
            {
                Instantiate(dropPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
