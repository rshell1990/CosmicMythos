using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Sacrifice Room floor rune ("Pad of Sorrow"):
    /// Stepping onto the rune deals damage (ignoring i-frames) and grants
    /// escalating payouts across 7+ steps: Dust -> Spark -> Soul Fire -> Golden Chest -> Relic -> Starlight.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SacrificeFloorPad2D : MonoBehaviour
    {
        [Header("Sacrifice Rules")]
        public float damagePerStep = 15f;
        public float stepCooldown = 0.9f;

        [Header("Escalating Payout Prefabs")]
        public GameObject dustPickupPrefab;
        public GameObject shatterSparkPickupPrefab;
        public GameObject goldenChestPrefab;
        public GameObject relicPedestalPrefab;

        private int _sacrificeCount;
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

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_cooldownTimer > 0f || !other.CompareTag("Player")) return;

            if (other.TryGetComponent(out CosmicHealth health) && !health.IsDead)
            {
                _cooldownTimer = stepCooldown;
                health.TakeDamage(damagePerStep, ignoreIFrames: true);
                if (!health.IsDead)
                {
                    TriggerSacrificeReward(health);
                }
            }
        }

        private void TriggerSacrificeReward(CosmicHealth playerHealth)
        {
            _sacrificeCount++;
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.35f, 0.45f), 12, 4.8f, 0.36f, 0.28f);

            switch (_sacrificeCount)
            {
                case 1:
                    SpawnOffset(dustPickupPrefab, Vector3.down * 1.1f);
                    CosmicModalUIController.Instance?.ShowPickupBanner("Sacrifice I", "The Mother accepts your offering.");
                    break;

                case 2:
                    SpawnOffset(shatterSparkPickupPrefab, Vector3.down * 1.1f);
                    CosmicModalUIController.Instance?.ShowPickupBanner("Sacrifice II", "Shatter Spark forged from pain.");
                    break;

                case 3:
                    playerHealth.AddSoulFire(15f);
                    CosmicAudioManager.Instance?.PlaySoulFire();
                    CosmicModalUIController.Instance?.ShowPickupBanner("Sacrifice III", "You feel blessed (+15 Soul Fire).");
                    break;

                case 4:
                    SpawnOffset(goldenChestPrefab, Vector3.up * 1.3f);
                    CosmicModalUIController.Instance?.ShowPickupBanner("Sacrifice IV", "A Golden Chest materializes!");
                    break;

                case 5:
                    playerHealth.AddSoulFire(35f);
                    CosmicAudioManager.Instance?.PlaySoulFire();
                    CosmicModalUIController.Instance?.ShowPickupBanner("Sacrifice V", "Sudden grace (+35 Soul Fire)!");
                    break;

                case 6:
                    SpawnOffset(relicPedestalPrefab, Vector3.up * 1.4f);
                    CosmicAudioManager.Instance?.PlaySoulFire();
                    CosmicModalUIController.Instance?.ShowPickupBanner("Sacrifice VI", "A Relic of the Mother awakens!");
                    break;

                default:
                    CosmicRunManager.Instance?.AddStarlight(10);
                    SpawnOffset(dustPickupPrefab, Vector3.down * 1.1f);
                    CosmicAudioManager.Instance?.PlaySoulFire();
                    CosmicModalUIController.Instance?.ShowPickupBanner($"Sacrifice {_sacrificeCount}", "+10 Persistent Starlight granted!");
                    break;
            }
        }

        private void SpawnOffset(GameObject prefab, Vector3 offset)
        {
            if (prefab == null) return;
            Instantiate(prefab, transform.position + offset, Quaternion.identity, transform.parent);
        }
    }
}
