using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Lil' Battery / Mega Battery world drop ("Starlight Cell"):
    /// Restores charges to the player's Active Relic (and refills charged Hymns).
    /// Remains on the floor if both the Active Relic and all Hymns are already at capacity.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AstralBatteryPickup2D : MonoBehaviour
    {
        [Header("Charge Settings")]
        public float chargeAmount = 2f;
        public bool fullRecharge = false;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            bool rechargedActive = other.TryGetComponent(out ActiveRelicHolder active)
                && active.TryRechargeFromBattery(chargeAmount, fullRecharge);

            bool rechargedHymns = false;
            if (other.TryGetComponent(out HymnDeckController deck) && deck.HasAnyDepletedChargedHymn())
            {
                deck.RefillAllCharges();
                rechargedHymns = true;
            }

            if (!rechargedActive && !rechargedHymns) return;

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.55f, 0.96f, 1f));
            Destroy(gameObject);
        }
    }
}
