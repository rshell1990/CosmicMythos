using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 2D floor hazard (e.g. volcanic magma fissure) dealing ticking burn damage on contact.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ArenaHazard2D : MonoBehaviour
    {
        public float damagePerTick = 8f;
        public float tickInterval = 0.45f;
        public bool damagesPlayer = true;
        public bool damagesEnemies = false;
        public bool ignoreIFrames = false;

        private float _tickTimer;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (_tickTimer > 0f) _tickTimer -= Time.deltaTime;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_tickTimer > 0f) return;

            bool validTarget = (damagesPlayer && other.CompareTag("Player"))
                || (damagesEnemies && other.CompareTag("Enemy"));

            if (!validTarget) return;

            if (other.TryGetComponent(out CosmicHealth health))
            {
                health.TakeDamage(damagePerTick, ignoreIFrames);
                _tickTimer = tickInterval;
            }
        }
    }
}
