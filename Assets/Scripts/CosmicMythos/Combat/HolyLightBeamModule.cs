using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Holy Light tear module ("Solar Judgment"):
    /// Chance (scales with Fortune) on impact to call down a celestial light pillar dealing AoE radiant damage.
    /// </summary>
    [CreateAssetMenu(fileName = "HolyLightBeamModule", menuName = "Cosmos/Modules/Holy Light Pillar")]
    public class HolyLightBeamModule : ProjectileBehaviorModule
    {
        [Range(0.05f, 1f)] public float baseProcChance = 0.16f;
        public float fortuneBonusPerPoint = 0.05f;
        [Range(0.25f, 0.9f)] public float maxProcChance = 0.75f;
        public float pillarRadius = 1.85f;
        public float pillarDamageMultiplier = 1.35f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            if (proj == null || target == null) return;
            TryStrikePillar(proj.ownerTransform, target.transform.position, proj.damage);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            TryStrikePillar(owner, hitPos, hitDamage);
        }

        private void TryStrikePillar(Transform owner, Vector3 targetPos, float baseDamage)
        {
            float fortune = 0f;
            if (owner != null && owner.TryGetComponent(out SiblingStats stats))
            {
                fortune = Mathf.Max(0f, stats.Fortune);
            }

            float chance = Mathf.Clamp(baseProcChance + fortune * fortuneBonusPerPoint, 0.05f, maxProcChance);
            if (Random.value > chance) return;

            Vector3 skyOrigin = targetPos + Vector3.up * 5.2f;
            CosmicBeamEffect2D.SpawnBeam(
                skyOrigin,
                targetPos,
                new Color(1f, 0.92f, 0.42f, 0.95f),
                Color.white,
                0.72f,
                0.24f
            );
            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(targetPos, new Color(1f, 0.92f, 0.48f), 14, 5f, 0.32f, 0.25f);

            float radiantDmg = Mathf.Max(6f, baseDamage * pillarDamageMultiplier);
            Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, pillarRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != null && hits[i].CompareTag("Enemy") && hits[i].TryGetComponent(out CosmicHealth hp) && !hp.IsDead)
                {
                    hp.TakeDamage(radiantDmg, ignoreIFrames: true);
                }
            }
        }
    }
}
