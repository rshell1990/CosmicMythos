using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Curse Room doorway thorns: deals thorn damage when crossed
    /// unless the player has active invulnerability frames (e.g., Dash or Mantle).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CurseThornThreshold2D : MonoBehaviour
    {
        [Header("Curse Threshold Rules")]
        public float thresholdDamage = 12f;
        public float retriggerCooldown = 0.7f;

        private float _cooldownTimer;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_cooldownTimer > 0f || !other.CompareTag("Player")) return;

            if (other.TryGetComponent(out CosmicHealth health) && !health.IsDead)
            {
                _cooldownTimer = retriggerCooldown;
                if (health.isInvulnerable)
                {
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.55f, 0.92f, 1f));
                    return;
                }

                health.TakeDamage(thresholdDamage, ignoreIFrames: false);
                CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.95f, 0.16f, 0.32f), 10, 4.5f, 0.3f, 0.25f);
            }
        }
    }
}
