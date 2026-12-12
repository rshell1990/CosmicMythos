using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Mysterious Liquid style projectile module:
    /// spawns lingering BlightCloudHazard2D pools on impact or expiration.
    /// </summary>
    [CreateAssetMenu(fileName = "BlightCloudModule", menuName = "Cosmos/Modules/Blight Cloud")]
    public class BlightCloudModule : ProjectileBehaviorModule
    {
        public GameObject blightCloudPrefab;
        [Range(0f, 1f)] public float spawnOnExpireChance = 0.45f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            if (proj != null) SpawnCloudAt(proj.transform.position, proj.damage);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            SpawnCloudAt(hitPos, hitDamage);
        }

        public override void OnProjectileExpire(CosmicProjectile2D proj)
        {
            if (proj != null && Random.value <= spawnOnExpireChance)
            {
                SpawnCloudAt(proj.transform.position, proj.damage);
            }
        }

        private void SpawnCloudAt(Vector3 pos, float baseDamage)
        {
            if (blightCloudPrefab == null) return;
            GameObject cloud = Instantiate(blightCloudPrefab, pos, Quaternion.identity);
            if (cloud.TryGetComponent(out BlightCloudHazard2D hazard))
            {
                hazard.damagePerTick = Mathf.Max(4f, baseDamage * 0.28f);
            }
        }
    }
}
