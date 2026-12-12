using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Tiny Planet style module: tears curve into a glowing swirling orbit
    /// around the Sibling while ignoring interior rock clutter.
    /// </summary>
    [CreateAssetMenu(fileName = "OrbitingTearModule", menuName = "Cosmos/Modules/Orbiting Tear")]
    public class OrbitingTearModule : ProjectileBehaviorModule
    {
        public float targetOrbitRadius = 2.35f;
        public float orbitAngularDegreesPerSec = 260f;
        public float radialPullStrength = 4.5f;
        public float lifetimeBonusMultiplier = 1.85f;

        public override void OnProjectileSpawn(CosmicProjectile2D proj)
        {
            proj.lifetime *= lifetimeBonusMultiplier;
            proj.ignoresObstacles = true;
        }

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            Transform center = proj.ownerTransform;
            if (center == null) return;

            Vector2 offset = (Vector2)proj.transform.position - (Vector2)center.position;
            float dist = offset.magnitude;
            if (dist < 0.05f) return;

            Vector2 radialDir = offset / dist;
            Vector2 tangentDir = new Vector2(-radialDir.y, radialDir.x);

            float radialError = targetOrbitRadius - dist;
            Vector2 desired = (tangentDir * (orbitAngularDegreesPerSec * Mathf.Deg2Rad * targetOrbitRadius * 0.1f)
                + radialDir * (radialError * radialPullStrength * 0.25f)).normalized;

            Vector2 blended = Vector2.Lerp(proj.Direction, desired, Time.deltaTime * 9f);
            proj.SetDirection(blended);
        }
    }
}
