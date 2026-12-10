using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style shootable TNT barrel ("Volatile Ember Core"):
    /// cracks rocks, breaks pots, reveals Secret Room barriers, damages enemies,
    /// and chain-detonates nearby Volatile Cores after taking hits or blast damage.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class VolatileCoreProp2D : MonoBehaviour
    {
        [Header("Health & Blast")]
        public int hitsToDetonate = 2;
        public float blastRadius = 3.8f;
        public float blastDamage = 55f;

        private bool _detonated;
        private SpriteRenderer _sr;

        private void Awake()
        {
            gameObject.tag = "Environment";
            _sr = GetComponent<SpriteRenderer>();
        }

        public void TakeTearHit()
        {
            if (_detonated) return;
            hitsToDetonate--;

            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(1f, 0.45f, 0.2f));
            if (_sr != null && hitsToDetonate > 0)
            {
                _sr.color = new Color(1f, 0.28f, 0.18f, 1f);
            }

            if (hitsToDetonate <= 0)
            {
                Detonate();
            }
        }

        public void Detonate()
        {
            if (_detonated) return;
            _detonated = true;

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnExplosionBurst(transform.position);
            CosmicCamera2D.Instance?.Shake(0.3f, 0.2f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, blastRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(blastDamage);
                    CosmicStatusEffects2D.ApplyBurn(hit.gameObject, 6f, 2.5f);
                }

                if (hit.TryGetComponent(out SecretWallBarrier2D secretWall))
                {
                    secretWall.RevealSecretPassage();
                }

                if (hit.TryGetComponent(out BreakableRock2D rock))
                {
                    rock.Shatter();
                }

                if (hit.TryGetComponent(out BreakablePot2D pot))
                {
                    pot.BreakNow();
                }

                if (hit.TryGetComponent(out VolatileCoreProp2D chainCore) && chainCore != this)
                {
                    chainCore.Detonate();
                }
            }

            Destroy(gameObject);
        }
    }
}
