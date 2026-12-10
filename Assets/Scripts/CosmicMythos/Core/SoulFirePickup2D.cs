using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// World pickup granting Soul Fire (Isaac-style Soul Hearts).
    /// Only consumed if the player is below maxSoulFire.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SoulFirePickup2D : MonoBehaviour
    {
        public float soulFireAmount = 25f;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            if (!other.TryGetComponent(out CosmicHealth health)) return;

            if (health.AddSoulFire(soulFireAmount))
            {
                CosmicAudioManager.Instance?.PlaySoulFire();
                Destroy(gameObject);
            }
        }
    }
}
