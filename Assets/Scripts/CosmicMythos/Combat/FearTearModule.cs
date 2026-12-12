using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Dark Matter / Mom's Perfume tear modifier:
    /// Chance (scales with Fortune) to inflict Fear on hit, sending non-boss enemies fleeing.
    /// </summary>
    [CreateAssetMenu(fileName = "FearTearModule", menuName = "Cosmos/Modules/Fear Tear")]
    public class FearTearModule : ProjectileBehaviorModule
    {
        [Range(0.05f, 1f)] public float baseFearChance = 0.22f;
        public float fortuneBonusPerPoint = 0.04f;
        public float fearDuration = 2.5f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            ApplyHit(proj != null ? proj.ownerTransform : null, target);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            ApplyHit(owner, target);
        }

        private void ApplyHit(Transform owner, Collider2D target)
        {
            if (target == null || !target.CompareTag("Enemy")) return;

            float fortune = 0f;
            if (owner != null && owner.TryGetComponent(out SiblingStats stats))
            {
                fortune = Mathf.Max(0f, stats.Fortune);
            }

            float chance = Mathf.Clamp(baseFearChance + fortune * fortuneBonusPerPoint, 0.05f, 0.85f);
            if (Random.value <= chance)
            {
                CosmicStatusEffects2D.ApplyFear(target.gameObject, fearDuration);
            }
        }
    }
}
