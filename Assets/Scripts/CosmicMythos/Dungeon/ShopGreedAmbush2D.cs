using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Greed Miniboss ambush inside Floor 3+ Shops:
    /// Has a chance on first Shop entry to summon Avarice, locking Shop doors until defeated,
    /// then showering Dust and dropping a Relic Pedestal or Merchant's Seal.
    /// </summary>
    public class ShopGreedAmbush2D : MonoBehaviour
    {
        public static bool GreedFoughtThisRun = false;

        [Header("Ambush Settings")]
        public int minFloorForAmbush = 3;
        [Range(0f, 1f)] public float ambushChance = 0.24f;
        public GameObject greedMinibossPrefab;
        public GameObject dustPickupPrefab;
        public GameObject relicPedestalPrefab;
        public EmotionItemData steamSaleRelic;

        private bool _triggered;
        private IslandCombatController2D _room;
        private ShopPedestalVending2D[] _pedestals;

        private void Awake()
        {
            _room = GetComponent<IslandCombatController2D>();
            _pedestals = GetComponentsInChildren<ShopPedestalVending2D>(true);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || GreedFoughtThisRun || !other.CompareTag("Player")) return;

            int floor = CosmicRunManager.Instance != null ? CosmicRunManager.Instance.currentFloor : 1;
            if (floor < minFloorForAmbush || greedMinibossPrefab == null) return;

            _triggered = true;
            if (Random.value > ambushChance) return;

            StartGreedAmbush();
        }

        private void StartGreedAmbush()
        {
            GreedFoughtThisRun = true;
            SetShopPedestalsInteractable(false);
            if (_room != null) _room.SetCombatDoorsLocked(true);

            GameObject boss = Instantiate(greedMinibossPrefab, transform.position + Vector3.up * 0.4f, Quaternion.identity, transform);
            boss.name = "Miniboss_AvariceGreed";

            if (boss.TryGetComponent(out CosmicHealth hp))
            {
                hp.maxHealth *= 1.15f;
                hp.currentHealth = hp.maxHealth;
                hp.SetBaseTint(new Color(1f, 0.86f, 0.28f));
                hp.onDeath.AddListener(OnGreedDefeated);
                BossHealthBarUI.Instance?.BindBoss("AVARICE, THE HOARDER", hp);
            }

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicModalUIController.Instance?.ShowPickupBanner("GREED AMBUSH!", "Defeat Avarice to unlock the Cosmic Shop!");
        }

        private void OnGreedDefeated()
        {
            if (_room != null) _room.SetCombatDoorsLocked(false);
            SetShopPedestalsInteractable(true);

            if (dustPickupPrefab != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 off = Random.insideUnitCircle.normalized * 0.85f;
                    Instantiate(dustPickupPrefab, (Vector2)transform.position + off, Quaternion.identity, transform);
                }
            }

            if (relicPedestalPrefab != null)
            {
                GameObject ped = Instantiate(relicPedestalPrefab, transform.position, Quaternion.identity, transform);
                if (steamSaleRelic != null && ped.TryGetComponent(out RelicWorldPickup2D pickup))
                {
                    pickup.fixedRelic = steamSaleRelic;
                }
            }

            CosmicModalUIController.Instance?.ShowPickupBanner("AVARICE SLAIN", "The Shop is open — claim your spoils!");
        }

        private void SetShopPedestalsInteractable(bool active)
        {
            if (_pedestals == null || _pedestals.Length == 0)
            {
                _pedestals = GetComponentsInChildren<ShopPedestalVending2D>(true);
            }
            for (int i = 0; i < _pedestals.Length; i++)
            {
                if (_pedestals[i] != null)
                {
                    _pedestals[i].gameObject.SetActive(active);
                }
            }
        }
    }
}
