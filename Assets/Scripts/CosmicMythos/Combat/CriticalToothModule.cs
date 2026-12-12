using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Tough Love / Apple critical tear module:
    /// Chance scales with SiblingStats.Fortune to transform projectiles into crimson-gold Shatter Fangs
    /// dealing boosted damage and knockback.
    /// </summary>
    [CreateAssetMenu(fileName = "CriticalToothModule", menuName = "Cosmos/Modules/Critical Tooth")]
    public class CriticalToothModule : ProjectileBehaviorModule
    {
        [Range(0.05f, 0.5f)] public float baseCritChance = 0.14f;
        public float fortuneScalingPerPoint = 0.05f;
        [Range(0.25f, 0.9f)] public float maxCritChance = 0.75f;
        public float critDamageMultiplier = 2.8f;
        public float critKnockbackMultiplier = 1.8f;
        public float critScaleMultiplier = 1.38f;
        public Color critTint = new Color(1f, 0.34f, 0.24f, 1f);

        public override void OnProjectileSpawn(CosmicProjectile2D proj)
        {
            if (proj == null) return;

            if (!ShouldCrit(proj.ownerTransform)) return;

            proj.damage *= critDamageMultiplier;
            proj.knockbackForce *= critKnockbackMultiplier;
            proj.transform.localScale *= critScaleMultiplier;

            if (proj.TryGetComponent(out SpriteRenderer sr))
            {
                sr.color = critTint;
            }
        }

        public override float RollDirectDamageMultiplier(Transform owner)
        {
            return ShouldCrit(owner) ? critDamageMultiplier : 1f;
        }

        private bool ShouldCrit(Transform owner)
        {
            float fortune = 0f;
            if (owner != null && owner.TryGetComponent(out SiblingStats stats))
            {
                fortune = stats.Fortune;
            }

            float chance = Mathf.Clamp(baseCritChance + Mathf.Max(0f, fortune) * fortuneScalingPerPoint, 0.05f, maxCritChance);
            return Random.value <= chance;
        }
    }
}
