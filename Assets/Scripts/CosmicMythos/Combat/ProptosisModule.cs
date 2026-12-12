using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Proptosis tear modifier ("Singularity Core"):
    /// Projectiles spawn oversized with 2.1x Power at point-blank range and lose size/damage as they approach max Reach.
    /// </summary>
    [CreateAssetMenu(fileName = "ProptosisModule", menuName = "Cosmos/Modules/Proptosis")]
    public class ProptosisModule : ProjectileBehaviorModule
    {
        public float closeRangeDamageMultiplier = 2.1f;
        public float farRangeDamageMultiplier = 0.35f;
        public float initialScaleMultiplier = 1.55f;

        public override void OnProjectileSpawn(CosmicProjectile2D proj)
        {
            if (proj == null) return;
            proj.damage *= closeRangeDamageMultiplier;
            proj.transform.localScale *= initialScaleMultiplier;
        }

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            if (proj == null || proj.lifetime <= 0.001f) return;

            // Smoothly decay damage and size proportionally over projectile travel lifetime
            float ratio = proj.ElapsedRatio;
            float decayStep = Mathf.Lerp(1f, farRangeDamageMultiplier / closeRangeDamageMultiplier, Time.deltaTime / Mathf.Max(0.15f, proj.lifetime));
            proj.damage = Mathf.Max(1f, proj.damage * decayStep);

            float minScale = 0.35f;
            if (ratio > 0.1f && proj.transform.localScale.x > minScale)
            {
                float shrink = Mathf.Max(minScale, proj.transform.localScale.x - Time.deltaTime * 0.85f);
                proj.transform.localScale = Vector3.one * shrink;
            }
        }
    }
}
