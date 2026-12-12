using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style persistent Shop Donation Machine ("Astral Vault"):
    /// Stores Cosmic Dust in PlayerPrefs across runs. Reaching 20+ donated Dust unlocks
    /// a permanent 25% Shop discount; bombing it with a Shatter Spark drops Dust back out.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShopDonationBox2D : MonoBehaviour
    {
        private const string DONATION_PREF_KEY = "Cosmos_ShopDonationDust";
        public const int DiscountThreshold = 20;

        [Header("Vault Rules")]
        public int dustPerDeposit = 5;
        public int dustPayoutOnBomb = 10;
        public KeyCode interactKey = KeyCode.F;
        public GameObject dustPickupPrefab;
        public TextMeshPro worldStatusLabel;

        private bool _isJammedThisFloor;
        private bool _playerInRange;
        private GameObject _playerObj;

        public static int GetSavedDonation() => PlayerPrefs.GetInt(DONATION_PREF_KEY, 0);
        public static bool IsShopDiscountActive() => GetSavedDonation() >= DiscountThreshold;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            RefreshLabel();
        }

        private void Update()
        {
            if (_playerInRange && !_isJammedThisFloor && Input.GetKeyDown(interactKey))
            {
                DepositDust();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;
            RefreshPrompt();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        private void RefreshPrompt()
        {
            if (_isJammedThisFloor)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
                return;
            }
            InteractionPromptHUD.Instance?.ShowPrompt(
                this,
                $"[{interactKey}] Donate {dustPerDeposit} Dust to Astral Vault ({GetSavedDonation()} Saved)"
            );
        }

        private void RefreshLabel()
        {
            if (worldStatusLabel == null) return;
            int total = GetSavedDonation();
            string tier = total >= DiscountThreshold ? "25% OFF ACTIVE!" : $"({total}/{DiscountThreshold} for -25%)";
            worldStatusLabel.text = _isJammedThisFloor
                ? "Vault Jammed"
                : $"Astral Vault [F]\n{total} Dust {tier}";
        }

        public void DepositDust()
        {
            if (_isJammedThisFloor || _playerObj == null) return;

            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || !wallet.TrySpendDust(dustPerDeposit)) return;

            bool hadDiscount = IsShopDiscountActive();
            int nextTotal = GetSavedDonation() + dustPerDeposit;
            PlayerPrefs.SetInt(DONATION_PREF_KEY, nextTotal);
            PlayerPrefs.Save();

            CosmicAudioManager.Instance?.PlayPickup();
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.55f, 0.92f, 1f));
            RefreshLabel();
            RefreshPrompt();

            if (!hadDiscount && IsShopDiscountActive())
            {
                CosmicAudioManager.Instance?.PlaySoulFire();
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Astral Vault Upgraded",
                    "20+ Dust stored! All Shop wares are permanently 25% off!"
                );
                ShopPedestalVending2D[] stalls = FindObjectsByType<ShopPedestalVending2D>(FindObjectsSortMode.None);
                for (int i = 0; i < stalls.Length; i++) stalls[i].StockPedestal();
            }
        }

        public void BombWithdraw()
        {
            if (_isJammedThisFloor) return;
            int stored = GetSavedDonation();
            if (stored <= 0)
            {
                _isJammedThisFloor = true;
                RefreshLabel();
                return;
            }

            int withdrawn = Mathf.Min(stored, dustPayoutOnBomb);
            PlayerPrefs.SetInt(DONATION_PREF_KEY, stored - withdrawn);
            PlayerPrefs.Save();
            _isJammedThisFloor = true;

            if (dustPickupPrefab != null)
            {
                int drops = Mathf.Max(1, withdrawn / 4);
                for (int i = 0; i < drops; i++)
                {
                    Vector2 scatter = Random.insideUnitCircle.normalized * 0.9f;
                    Instantiate(dustPickupPrefab, transform.position + (Vector3)scatter, Quaternion.identity, transform.parent);
                }
            }
            else
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                player?.GetComponent<RunCurrencyWallet>()?.AddDust(withdrawn);
            }

            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(1f, 0.85f, 0.35f));
            InteractionPromptHUD.Instance?.HidePrompt(this);
            RefreshLabel();
        }
    }
}
