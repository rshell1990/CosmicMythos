using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Jacob's Ladder style module: hitting an enemy discharges electric Starlight arcs
    /// onto nearby enemies using CosmicBeamEffect2D.
    /// </summary>
    [CreateAssetMenu(fileName = "ChainArcModule", menuName = "Cosmos/Modules/Chain Starlight Arc")]
    public class ChainArcModule : ProjectileBehaviorModule
    {
        public float chainRadius = 4.5f;
        public int maxChainTargets = 2;
        public float chainDamageMultiplier = 0.48f;
        public Color arcColor = new Color(0.45f, 0.92f, 1f, 0.95f);

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            if (proj != null) TriggerChainArc(target, proj.damage);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            TriggerChainArc(target, hitDamage);
        }

        private void TriggerChainArc(Collider2D target, float baseDamage)
        {
            if (target == null) return;

            Collider2D[] nearby = Physics2D.OverlapCircleAll(target.transform.position, chainRadius);
            int chained = 0;

            for (int i = 0; i < nearby.Length && chained < maxChainTargets; i++)
            {
                Collider2D col = nearby[i];
                if (col == null || col == target || !col.CompareTag("Enemy")) continue;
                if (!col.TryGetComponent(out CosmicHealth enemyHp) || enemyHp.IsDead) continue;

                CosmicBeamEffect2D.SpawnBeam(
                    target.transform.position,
                    col.transform.position,
                    arcColor,
                    Color.white,
                    0.18f,
                    0.14f
                );

                enemyHp.TakeDamage(baseDamage * chainDamageMultiplier, ignoreIFrames: true);
                CosmicVFXSpawner.Instance?.SpawnHitSparks(col.transform.position, arcColor);
                chained++;
            }
        }
    }
}
