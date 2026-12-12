using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Scorpio / Common Cold venom tear modifier:
    /// Inflicts reliable Burn DoT and Chill slow on every projectile impact.
    /// </summary>
    [CreateAssetMenu(fileName = "VenomTearModule", menuName = "Cosmos/Modules/Venom Tear")]
    public class VenomTearModule : ProjectileBehaviorModule
    {
        public float burnDamageRatio = 0.3f;
        public float burnDuration = 3.5f;
        [Range(0.35f, 0.95f)] public float chillSpeedMult = 0.72f;
        public float chillDuration = 2.2f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            ApplyVenom(target, proj != null ? proj.damage : 10f);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            ApplyVenom(target, hitDamage);
        }

        private void ApplyVenom(Collider2D target, float baseDmg)
        {
            if (target == null || !target.CompareTag("Enemy")) return;
            CosmicStatusEffects2D.ApplyBurn(target.gameObject, Mathf.Max(2f, baseDmg * burnDamageRatio), burnDuration);
            CosmicStatusEffects2D.ApplyChill(target.gameObject, chillSpeedMult, chillDuration);
        }
    }
}
