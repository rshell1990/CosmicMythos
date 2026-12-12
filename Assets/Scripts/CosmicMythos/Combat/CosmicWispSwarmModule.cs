using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Guppy-style projectile module: hitting an enemy has a chance
    /// to conjure a homing Cosmic Wisp minion around the Sibling.
    /// </summary>
    [CreateAssetMenu(fileName = "CosmicWispSwarmModule", menuName = "Cosmos/Modules/Cosmic Wisp Swarm")]
    public class CosmicWispSwarmModule : ProjectileBehaviorModule
    {
        public GameObject wispMinionPrefab;
        [Range(0f, 1f)] public float spawnChanceOnHit = 0.35f;
        public int wispsPerTrigger = 1;

        public override void OnProjectileHit(CosmicProjectile2D proj, Collider2D target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                TrySpawnWisp(player.transform, proj.transform.position);
            }
        }

        public override void OnDirectAttackHit(Transform owner, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            TrySpawnWisp(owner, hitPos);
        }

        public void TrySpawnWisp(Transform owner, Vector3 spawnOrigin)
        {
            if (wispMinionPrefab == null || owner == null) return;
            if (Random.value <= spawnChanceOnHit)
            {
                CosmicWispMinion2D.SpawnSwarm(wispMinionPrefab, owner, spawnOrigin, wispsPerTrigger);
            }
        }
    }
}
