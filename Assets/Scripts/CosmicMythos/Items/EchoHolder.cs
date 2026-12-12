using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Holds 1 single-use Echo consumable (Tab by default so Q/E stay free for L1/R1 card cycling).
    /// </summary>
    public class EchoHolder : MonoBehaviour
    {
        [Header("Held 1-Use Consumable Slot (Echo or Capsule)")]
        public EchoConsumableData heldEcho;
        public int heldCapsuleColor = -1;
        public GameObject echoDropPrefab;
        public GameObject capsuleDropPrefab;
        public KeyCode activateKey = KeyCode.Tab;

        public bool HasCapsule => heldCapsuleColor >= 0;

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
            if (Time.timeScale <= 0f || !Input.GetKeyDown(activateKey)) return;

            if (heldCapsuleColor >= 0)
            {
                UseHeldCapsule();
            }
            else if (heldEcho != null)
            {
                UseHeldEcho();
            }
        }

        public void ClearSlotForNewRun()
        {
            heldEcho = null;
            heldCapsuleColor = -1;
        }

        public bool PickupEcho(EchoConsumableData newEcho, GameObject dropPrefabOnSwap = null)
        {
            if (newEcho == null) return false;

            DropPreviousConsumable(dropPrefabOnSwap);
            heldEcho = newEcho;
            heldCapsuleColor = -1;
            CosmicModalUIController.Instance?.ShowPickupBanner(newEcho.echoName, newEcho.loreEffectText);
            return true;
        }

        public bool PickupCapsule(int colorIndex, GameObject dropPrefabOnSwap = null)
        {
            if (colorIndex < 0) return false;

            DropPreviousConsumable(dropPrefabOnSwap);
            heldEcho = null;
            heldCapsuleColor = colorIndex;
            string name = AstralCapsuleSystem.GetOrEnsureInstance().GetDisplayName(colorIndex);
            CosmicModalUIController.Instance?.ShowPickupBanner(name, $"Press [{activateKey}] to consume.");
            return true;
        }

        private void DropPreviousConsumable(GameObject fallbackSwapPrefab)
        {
            if (heldEcho != null)
            {
                GameObject prefab = echoDropPrefab != null ? echoDropPrefab : fallbackSwapPrefab;
                if (prefab != null)
                {
                    GameObject dropped = Instantiate(prefab, transform.position, Quaternion.identity);
                    if (dropped.TryGetComponent(out EchoWorldPickup2D pickup))
                    {
                        pickup.echoData = heldEcho;
                        pickup.StartCooldown(1.0f);
                    }
                }
            }
            else if (heldCapsuleColor >= 0)
            {
                GameObject prefab = capsuleDropPrefab != null ? capsuleDropPrefab : fallbackSwapPrefab;
                if (prefab != null)
                {
                    GameObject dropped = Instantiate(prefab, transform.position, Quaternion.identity);
                    if (dropped.TryGetComponent(out CapsuleWorldPickup2D capsule))
                    {
                        capsule.SetColorIndex(heldCapsuleColor);
                        capsule.StartCooldown(1.0f);
                    }
                }
            }
        }

        public void UseHeldCapsule()
        {
            if (heldCapsuleColor < 0) return;
            int idx = heldCapsuleColor;
            heldCapsuleColor = -1;
            AstralCapsuleSystem.GetOrEnsureInstance().ConsumeCapsule(idx, gameObject);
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

                case EchoEffectType.EchoOfPerthro:
                    RerollRoomPedestals2D();
                    break;

                case EchoEffectType.EchoOfTheSun:
                    if (_health != null) _health.Heal(_health.maxHealth);
                    FindFirstObjectByType<CosmicFloorGenerator2D>()?.RevealEntireFloorMap();
                    DamageNearbyEnemies2D(active.numericValue > 0f ? active.numericValue : 55f, 15f);
                    CosmicModalUIController.Instance?.ShowPickupBanner(active.echoName, "Full Life restored, floor revealed, and foes scorched!");
                    break;

                case EchoEffectType.EchoOfTheHermit:
                    TeleportToRoomType(RoomType.Shop);
                    CosmicModalUIController.Instance?.ShowPickupBanner(active.echoName, "Warped directly to the Cosmic Shop.");
                    break;

                case EchoEffectType.EchoOfDoubleDust:
                    if (_wallet != null)
                    {
                        int gainedDust = Mathf.Max(10, _wallet.cosmicDust);
                        _wallet.AddDust(gainedDust);
                        _wallet.AddKeys(1);
                    }
                    CosmicModalUIController.Instance?.ShowPickupBanner(active.echoName, "Cosmic Dust doubled (+10 min) and +1 Astral Key!");
                    break;

                case EchoEffectType.EchoOfTheJoker:
                    TeleportToRoomType(RoomType.Prayer);
                    CosmicModalUIController.Instance?.ShowPickupBanner(active.echoName, "Warped directly to the Prayer Sanctuary.");
                    break;
            }
        }

        private void DamageNearbyEnemies2D(float damageAmount, float radius)
        {
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.88f, 0.35f), 20, 7f, 0.4f, 0.3f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth enemyHealth) && !enemyHealth.isPlayer)
                {
                    enemyHealth.TakeDamage(damageAmount);
                }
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

        private void RerollRoomPedestals2D()
        {
            const float roomRange = 16f;
            int rerolledCount = 0;

            RelicWorldPickup2D[] relics = FindObjectsByType<RelicWorldPickup2D>(FindObjectsSortMode.None);
            for (int i = 0; i < relics.Length; i++)
            {
                if (Vector2.Distance(transform.position, relics[i].transform.position) <= roomRange)
                {
                    relics[i].RerollRelic();
                    rerolledCount++;
                }
            }

            ShopPedestalVending2D[] shopPedestals = FindObjectsByType<ShopPedestalVending2D>(FindObjectsSortMode.None);
            for (int i = 0; i < shopPedestals.Length; i++)
            {
                if (Vector2.Distance(transform.position, shopPedestals[i].transform.position) <= roomRange)
                {
                    shopPedestals[i].StockPedestal();
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(shopPedestals[i].transform.position, Color.cyan);
                    rerolledCount++;
                }
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicModalUIController.Instance?.ShowPickupBanner(
                "Echo of the Fracture",
                rerolledCount > 0 ? $"Rerolled {rerolledCount} pedestal(s) in the chamber." : "No pedestals nearby to reroll."
            );
        }
    }
}
