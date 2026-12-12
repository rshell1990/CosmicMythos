using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Haemolacria / Contagion style module:
    /// slaying an enemy bursts a radial ring of mini CosmicProjectile2D tears outward.
    /// </summary>
    [CreateAssetMenu(fileName = "BurstOnKillModule", menuName = "Cosmos/Modules/Burst On Kill")]
    public class BurstOnKillModule : ProjectileBehaviorModule
    {
        public int burstCount = 6;
        public float damageMultiplier = 0.55f;
        public float lifetimeMultiplier = 0.6f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            if (proj == null || target == null) return;
            if (proj.splitGeneration >= proj.maxSplitGeneration) return;
            if (!target.TryGetComponent(out CosmicHealth hp) || !hp.IsDead) return;

            GameObject prefab = proj.projectilePrefab != null ? proj.projectilePrefab : proj.gameObject;
            float step = 360f / Mathf.Max(1, burstCount);

            for (int i = 0; i < burstCount; i++)
            {
                float rad = (step * i) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

                GameObject shard = Instantiate(prefab, target.transform.position + (Vector3)(dir * 0.35f), Quaternion.identity);
                if (shard.TryGetComponent(out CosmicProjectile2D child))
                {
                    child.damage = proj.damage * damageMultiplier;
                    child.speed = proj.speed * 0.9f;
                    child.lifetime = proj.lifetime * lifetimeMultiplier;
                    child.projectilePrefab = prefab;
                    child.starNodePrefab = proj.starNodePrefab;
                    child.ownerTransform = proj.ownerTransform;
                    child.Initialize(dir, proj.splitGeneration + 1, proj.leaveStarOnExpire);
                }
            }
        }
    }
}
