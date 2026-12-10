using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Cupid's Arrow / Rubber Cement synergy: adds enemy piercing and wall bounces.
    /// </summary>
    [CreateAssetMenu(fileName = "PiercingBounceModule", menuName = "Cosmos/Modules/Piercing & Bounce")]
    public class PiercingBounceModule : ProjectileBehaviorModule
    {
        public int extraPierces = 2;
        public int extraWallBounces = 2;

        public override void OnProjectileSpawn(CosmicProjectile2D proj)
        {
            proj.pierceRemaining += extraPierces;
            proj.wallBouncesRemaining += extraWallBounces;
        }
    }
}
