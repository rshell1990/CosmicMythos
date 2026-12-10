using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Spoon Bender-style homing synergy: curves tears toward the nearest enemy.
    /// </summary>
    [CreateAssetMenu(fileName = "HomingTearModule", menuName = "Cosmos/Modules/Homing Tear")]
    public class HomingTearModule : ProjectileBehaviorModule
    {
        public float searchRadius = 5.5f;
        public float turnSpeedDegreesPerSec = 280f;

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(proj.transform.position, searchRadius);
            Transform closest = null;
            float bestDistSq = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                if (!hits[i].CompareTag("Enemy")) continue;
                float dSq = ((Vector2)hits[i].transform.position - (Vector2)proj.transform.position).sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    closest = hits[i].transform;
                }
            }

            if (closest == null) return;

            Vector2 toEnemy = ((Vector2)closest.position - (Vector2)proj.transform.position).normalized;
            Vector2 currentDir = proj.Direction;
            float maxRadians = turnSpeedDegreesPerSec * Mathf.Deg2Rad * Time.deltaTime;
            Vector2 newDir = Vector3.RotateTowards(currentDir, toEnemy, maxRadians, 0f);
            proj.SetDirection(newDir);
        }
    }
}
