using UnityEngine;

namespace CosmicMythos
{
    [CreateAssetMenu(fileName = "StarTearModule", menuName = "Cosmos/Modules/Star Tear Trail")]
    public class StarTearModule : ProjectileBehaviorModule
    {
        public GameObject starNodePrefab;
        [Range(0f, 1f)] public float spawnChance = 0.35f;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            if (target != null && target.CompareTag("Enemy"))
            {
                CosmicStatusEffects2D.ApplyChill(target.gameObject, 0.7f, 2.0f);
            }
        }

        public override void OnProjectileExpire(CosmicProjectile2D proj)
        {
            if (starNodePrefab != null && Random.value <= spawnChance)
            {
                Instantiate(starNodePrefab, proj.transform.position, Quaternion.identity);
            }
        }
    }
}
