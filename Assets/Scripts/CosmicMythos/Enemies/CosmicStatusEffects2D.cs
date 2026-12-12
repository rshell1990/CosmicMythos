using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Modular Burn (Solar DoT) and Chill (Starlight Slow) status effects for enemies and bosses.
    /// Attached dynamically on hit via static helpers.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class CosmicStatusEffects2D : MonoBehaviour
    {
        private CosmicHealth _health;
        private CosmicEnemyAI2D _ai;

        private float _burnTimer;
        private float _burnTickTimer;
        private float _burnDamagePerTick;

        private float _chillTimer;
        private float _chillSpeedMult = 1f;

        private float _fearTimer;

        public static void ApplyBurn(GameObject target, float damagePerTick, float duration = 3.0f)
        {
            if (target == null || damagePerTick <= 0f) return;

            CosmicStatusEffects2D fx = GetOrAdd(target);
            fx._burnDamagePerTick = Mathf.Max(fx._burnDamagePerTick, damagePerTick);
            fx._burnTimer = Mathf.Max(fx._burnTimer, duration);
        }

        public static void ApplyChill(GameObject target, float speedMultiplier = 0.65f, float duration = 2.5f)
        {
            if (target == null) return;

            CosmicStatusEffects2D fx = GetOrAdd(target);
            fx._chillSpeedMult = Mathf.Min(fx._chillSpeedMult, Mathf.Clamp(speedMultiplier, 0.25f, 1f));
            fx._chillTimer = Mathf.Max(fx._chillTimer, duration);
            if (fx._ai != null) fx._ai.speedMultiplier = fx._chillSpeedMult;
        }

        public static void ApplyFear(GameObject target, float duration = 2.5f)
        {
            if (target == null) return;

            CosmicStatusEffects2D fx = GetOrAdd(target);
            fx._fearTimer = Mathf.Max(fx._fearTimer, duration);
            if (fx._ai != null && !fx._ai.isMiniboss)
            {
                fx._ai.isFeared = true;
            }
            CosmicVFXSpawner.Instance?.SpawnHitSparks(target.transform.position, new Color(0.68f, 0.35f, 0.95f));
        }

        private static CosmicStatusEffects2D GetOrAdd(GameObject target)
        {
            CosmicStatusEffects2D fx = target.GetComponent<CosmicStatusEffects2D>();
            if (fx == null) fx = target.AddComponent<CosmicStatusEffects2D>();
            return fx;
        }

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _ai = GetComponent<CosmicEnemyAI2D>();
        }

        private void Update()
        {
            if (_health == null || _health.IsDead) return;

            if (_burnTimer > 0f)
            {
                _burnTimer -= Time.deltaTime;
                _burnTickTimer += Time.deltaTime;

                if (_burnTickTimer >= 0.5f)
                {
                    _burnTickTimer = 0f;
                    _health.TakeDamage(_burnDamagePerTick, ignoreIFrames: true);
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(1f, 0.55f, 0.15f));
                }

                if (_burnTimer <= 0f)
                {
                    _burnDamagePerTick = 0f;
                    _burnTickTimer = 0f;
                }
            }

            if (_chillTimer > 0f)
            {
                _chillTimer -= Time.deltaTime;
                if (_chillTimer <= 0f)
                {
                    _chillSpeedMult = 1f;
                    if (_ai != null) _ai.speedMultiplier = 1f;
                }
            }

            if (_fearTimer > 0f)
            {
                _fearTimer -= Time.deltaTime;
                if (_fearTimer <= 0f && _ai != null)
                {
                    _ai.isFeared = false;
                }
            }
        }
    }
}
