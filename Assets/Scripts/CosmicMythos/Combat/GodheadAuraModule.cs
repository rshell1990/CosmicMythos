using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Godhead aura module ("Halo of the First Sun"):
    /// Projectiles emit a luminous damaging aura during flight that repeatedly zaps nearby enemies.
    /// </summary>
    [CreateAssetMenu(fileName = "GodheadAuraModule", menuName = "Cosmos/Modules/Godhead Aura")]
    public class GodheadAuraModule : ProjectileBehaviorModule
    {
        public float auraRadius = 1.85f;
        public float tickInterval = 0.22f;
        public float auraDamageRatio = 0.34f;
        public Color auraSparkColor = new Color(1f, 0.92f, 0.42f, 0.95f);

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            if (proj == null || !proj.ConsumeAuraTick(tickInterval)) return;

            float dmg = Mathf.Max(1.5f, proj.damage * auraDamageRatio);
            Collider2D[] hits = Physics2D.OverlapCircleAll(proj.transform.position, auraRadius);
            bool hitAny = false;

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != null && hits[i].CompareTag("Enemy") && hits[i].TryGetComponent(out CosmicHealth enemyHp) && !enemyHp.IsDead)
                {
                    enemyHp.TakeDamage(dmg, ignoreIFrames: true);
                    hitAny = true;
                }
            }

            if (hitAny)
            {
                CosmicVFXSpawner.Instance?.SpawnHitSparks(proj.transform.position, auraSparkColor);
            }
        }
    }
}
