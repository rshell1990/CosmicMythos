using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Lump of Coal projectile module ("Ember of the Deep Void"):
    /// Projectiles grow larger and deal progressively higher damage the further they travel.
    /// </summary>
    [CreateAssetMenu(fileName = "CoalScalingModule", menuName = "Cosmos/Modules/Coal Distance Scaling")]
    public class CoalScalingModule : ProjectileBehaviorModule
    {
        public float damageGrowthPerSecond = 1.05f;
        public float scaleGrowthPerSecond = 0.65f;
        public float maxScale = 2.4f;
        public Color deepCoalTint = new Color(1f, 0.52f, 0.22f, 1f);

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            if (proj == null) return;

            proj.damage *= 1f + damageGrowthPerSecond * Time.deltaTime;

            if (proj.transform.localScale.x < maxScale)
            {
                float next = Mathf.Min(maxScale, proj.transform.localScale.x + scaleGrowthPerSecond * Time.deltaTime);
                proj.transform.localScale = Vector3.one * next;
            }

            if (proj.ElapsedRatio > 0.35f && proj.TryGetComponent(out SpriteRenderer sr))
            {
                sr.color = Color.Lerp(sr.color, deepCoalTint, Time.deltaTime * 4f);
            }
        }
    }
}
