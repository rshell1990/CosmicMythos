using UnityEngine;

namespace CosmicMythos
{
    public abstract class ProjectileBehaviorModule : ScriptableObject
    {
        public virtual void OnProjectileSpawn(CosmicProjectile2D proj) { }
        public virtual void OnProjectileUpdate(CosmicProjectile2D proj) { }
        public virtual void OnProjectileHit(CosmicProjectile2D proj, Collider2D target) { }
        public virtual void OnProjectileExpire(CosmicProjectile2D proj) { }
        public virtual void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos) { }
        public virtual float RollDirectDamageMultiplier(Transform owner) => 1f;
        public virtual bool ShouldFireCardinalCross(Transform owner) => false;
    }
}
