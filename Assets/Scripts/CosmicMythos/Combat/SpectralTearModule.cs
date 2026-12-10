using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Ouija Board / Spirit of the Night style module:
    /// tears phase smoothly over interior rocks & urns with ghostly translucency.
    /// </summary>
    [CreateAssetMenu(fileName = "SpectralTearModule", menuName = "Cosmos/Modules/Spectral Tear")]
    public class SpectralTearModule : ProjectileBehaviorModule
    {
        [Range(0.25f, 1f)] public float spectralAlpha = 0.68f;

        public override void OnProjectileSpawn(CosmicProjectile2D proj)
        {
            proj.ignoresObstacles = true;
            if (proj.TryGetComponent(out SpriteRenderer sr))
            {
                Color c = sr.color;
                c.a = spectralAlpha;
                sr.color = c;
            }
        }
    }
}
