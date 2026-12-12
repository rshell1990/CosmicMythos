using UnityEngine;

namespace CosmicMythos
{
    [CreateAssetMenu(fileName = "SolarFlareModule", menuName = "Cosmos/Modules/Solar Flare AoE")]
    public class SolarFlareModule : ProjectileBehaviorModule
    {
        public GameObject solarHazardPrefab;
        public float explosionRadius = 2.5f;
        public float burnDamageMultiplier = 0.5f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            if (proj != null) TriggerSolarFlare(proj.transform.position, proj.damage);
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            TriggerSolarFlare(hitPos, hitDamage);
        }

        private void TriggerSolarFlare(Vector3 origin, float baseDamage)
        {
            if (solarHazardPrefab != null)
            {
                Instantiate(solarHazardPrefab, origin, Quaternion.identity);
            }

            float burnDamage = baseDamage * burnDamageMultiplier;
            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, explosionRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(burnDamage);
                    CosmicStatusEffects2D.ApplyBurn(hit.gameObject, Mathf.Max(2f, burnDamage * 0.45f), 3.0f);
                }
            }
        }
    }
}
