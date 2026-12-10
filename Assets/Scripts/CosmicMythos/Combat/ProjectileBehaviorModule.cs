using UnityEngine;

namespace CosmicMythos
{
    public abstract class ProjectileBehaviorModule : ScriptableObject
    {
        public virtual void OnProjectileSpawn(CosmicProjectile2D proj) { }
        public virtual void OnProjectileUpdate(CosmicProjectile2D proj) { }
        public virtual void OnProjectileHit(CosmicProjectile2D proj, Collider2D target) { }
        public virtual void OnProjectileExpire(CosmicProjectile2D proj) { }
    }
}
