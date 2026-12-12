using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Strange Attractor tear module:
    /// Tears emit a subtle gravitational field pulling nearby non-boss enemies and loose pickups
    /// toward the projectile path.
    /// </summary>
    [CreateAssetMenu(fileName = "MagnetPullModule", menuName = "Cosmos/Modules/Magnet Pull")]
    public class MagnetPullModule : ProjectileBehaviorModule
    {
        public float pullRadius = 3.6f;
        public float enemyPullSpeed = 2.6f;
        public float pickupPullSpeed = 4.5f;

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            if (proj == null) return;

            Vector2 center = proj.transform.position;
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, pullRadius);

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null) continue;

                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicEnemyAI2D ai) && !ai.isMiniboss)
                {
                    Vector2 nextPos = Vector2.MoveTowards(hit.transform.position, center, enemyPullSpeed * Time.deltaTime);
                    hit.transform.position = new Vector3(nextPos.x, nextPos.y, hit.transform.position.z);
                }
                else if (hit.GetComponent<WorldPickupBob2D>() != null)
                {
                    Vector2 nextPos = Vector2.MoveTowards(hit.transform.position, center, pickupPullSpeed * Time.deltaTime);
                    hit.transform.position = new Vector3(nextPos.x, nextPos.y, hit.transform.position.z);
                }
            }
        }
    }
}
