using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Head of the Keeper style module:
    /// hitting enemies has a chance to knock loose Cosmic Dust onto the arena floor.
    /// </summary>
    [CreateAssetMenu(fileName = "DustOnHitModule", menuName = "Cosmos/Modules/Dust On Hit")]
    public class DustOnHitModule : ProjectileBehaviorModule
    {
        public GameObject dustPickupPrefab;
        [Range(0f, 1f)] public float dropChanceOnHit = 0.14f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            TryDropDust(target);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            TryDropDust(target);
        }

        private void TryDropDust(Collider2D target)
        {
            if (dustPickupPrefab == null || target == null) return;
            if (Random.value <= dropChanceOnHit)
            {
                Vector2 scatter = Random.insideUnitCircle.normalized * 0.55f;
                Instantiate(dustPickupPrefab, (Vector2)target.transform.position + scatter, Quaternion.identity);
                CosmicVFXSpawner.Instance?.SpawnHitSparks(target.transform.position, new Color(1f, 0.88f, 0.35f));
            }
        }
    }
}
