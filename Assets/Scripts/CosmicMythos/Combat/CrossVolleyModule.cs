using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Loki's Horns cross-shot module:
    /// Chance (scales with Fortune) on each cast to fire 3 extra cardinal bolts (Left, Right, Rear).
    /// </summary>
    [CreateAssetMenu(fileName = "CrossVolleyModule", menuName = "Cosmos/Modules/Cross Volley")]
    public class CrossVolleyModule : ProjectileBehaviorModule
    {
        [Range(0.1f, 1f)] public float baseProcChance = 0.28f;
        public float fortuneScalingPerPoint = 0.05f;
        [Range(0.3f, 1f)] public float maxProcChance = 0.85f;

        public override bool ShouldFireCardinalCross(Transform owner)
        {
            float fortune = 0f;
            if (owner != null && owner.TryGetComponent(out SiblingStats stats))
            {
                fortune = Mathf.Max(0f, stats.Fortune);
            }

            float chance = Mathf.Clamp(baseProcChance + fortune * fortuneScalingPerPoint, 0.1f, maxProcChance);
            return Random.value <= chance;
        }
    }
}
