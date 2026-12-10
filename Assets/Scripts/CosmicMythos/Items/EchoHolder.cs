using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Holds 1 single-use Echo consumable (Tab by default so Q/E stay free for L1/R1 card cycling).
    /// </summary>
    public class EchoHolder : MonoBehaviour
    {
        [Header("Held 1-Use Echo Slot")]
        public EchoConsumableData heldEcho;
        public KeyCode activateKey = KeyCode.Tab;

        private CosmicHealth _health;
        private HymnDeckController _deck;
        private RunCurrencyWallet _wallet;
        private Rigidbody2D _rb;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _deck = GetComponent<HymnDeckController>();
            _wallet = GetComponent<RunCurrencyWallet>();
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (heldEcho != null && Time.timeScale > 0f && Input.GetKeyDown(activateKey))
            {
                UseHeldEcho();
            }
        }

        public bool PickupEcho(EchoConsumableData newEcho, GameObject dropPrefabOnSwap = null)
        {
            if (newEcho == null) return false;

            if (heldEcho != null && dropPrefabOnSwap != null)
            {
                GameObject dropped = Instantiate(dropPrefabOnSwap, transform.position, Quaternion.identity);
                if (dropped.TryGetComponent(out EchoWorldPickup2D pickup))
                {
                    pickup.echoData = heldEcho;
                    pickup.StartCooldown(1.0f);
                }
            }

            heldEcho = newEcho;
            CosmicModalUIController.Instance?.ShowPickupBanner(newEcho.echoName, newEcho.loreEffectText);
            return true;
        }

        public void UseHeldEcho()
        {
            if (heldEcho == null) return;

            EchoConsumableData active = heldEcho;
            heldEcho = null;

            switch (active.effectType)
            {
                case EchoEffectType.EchoOfLoneliness:
                    TeleportToRoomType(RoomType.Boss);
                    break;

                case EchoEffectType.EchoOfThe32ndCut:
                    SplitAllRoomProjectiles2D();
                    break;

                case EchoEffectType.EchoOfFirstTear:
                    SpawnStarRing2D(active.spawnPrefab, Mathf.RoundToInt(active.numericValue));
                    break;

                case EchoEffectType.EchoOfReverence:
                    if (_deck != null) _deck.RefillAllCharges();
                    break;

                case EchoEffectType.EchoOfMothersHeart:
                    if (_health != null) _health.Heal(active.numericValue);
                    if (_wallet != null) _wallet.AddDust(10);
                    break;

                case EchoEffectType.EchoOfSoulFire:
                    if (_health != null) _health.AddSoulFire(active.numericValue);
                    break;
            }
        }

        private void TeleportToRoomType(RoomType targetType)
        {
            IslandCombatController2D[] rooms = FindObjectsByType<IslandCombatController2D>(FindObjectsSortMode.None);
            for (int i = 0; i < rooms.Length; i++)
            {
                if (rooms[i].roomType == targetType)
                {
                    Vector2 dest = rooms[i].transform.position;
                    if (_rb != null) _rb.position = dest;
                    else transform.position = dest;
                    return;
                }
            }
        }

        private void SplitAllRoomProjectiles2D()
        {
            CosmicProjectile2D[] activeProjectiles = FindObjectsByType<CosmicProjectile2D>(FindObjectsSortMode.None);
            for (int i = 0; i < activeProjectiles.Length; i++)
            {
                activeProjectiles[i].TrySplit();
            }
        }

        private void SpawnStarRing2D(GameObject starPrefab, int count)
        {
            if (starPrefab == null) return;
            int starCount = Mathf.Clamp(count, 3, 8);
            float radius = 3.2f;

            for (int i = 0; i < starCount; i++)
            {
                float angle = (Mathf.PI * 2f / starCount) * i;
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                Instantiate(starPrefab, (Vector2)transform.position + offset, Quaternion.identity);
            }
        }
    }
}
