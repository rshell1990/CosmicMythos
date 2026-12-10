using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Red Heart pickup restoring base HP. Not consumed when already at maxHealth.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HealthPickup2D : MonoBehaviour
    {
        public float healAmount = 20f;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            if (!other.TryGetComponent(out CosmicHealth health)) return;
            if (health.currentHealth >= health.maxHealth) return;

            health.Heal(healAmount);
            CosmicAudioManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }
}
