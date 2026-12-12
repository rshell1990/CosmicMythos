using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// World pickup granting Void Ash (Isaac-style Black Hearts) which shields above Soul Fire
    /// and unleashes a room-damaging Void Nova whenever a 25-point segment shatters.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class VoidAshPickup2D : MonoBehaviour
    {
        public float voidAshAmount = 25f;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            if (!other.TryGetComponent(out CosmicHealth health)) return;

            if (health.AddVoidAsh(voidAshAmount))
            {
                CosmicAudioManager.Instance?.PlaySoulFire();
                CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 0.22f, 0.85f), 10, 4.2f, 0.3f, 0.2f);
                Destroy(gameObject);
            }
        }
    }
}
