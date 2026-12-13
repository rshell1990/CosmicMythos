using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// World pickup for Cosmic Dust, Astral Keys, or Shatter Sparks.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CurrencyWorldPickup2D : MonoBehaviour
    {
        public enum CurrencyKind { CosmicDust, AstralKey, ShatterSpark, GoldenKey, GoldenSpark }

        public CurrencyKind kind = CurrencyKind.CosmicDust;
        public int amount = 3;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            if (!other.TryGetComponent(out RunCurrencyWallet wallet)) return;

            bool doubled = SiblingInventory.HasDoublePickupYield;
            switch (kind)
            {
                case CurrencyKind.CosmicDust:
                    wallet.AddDust(doubled ? amount + Mathf.Max(1, amount / 2) : amount);
                    break;
                case CurrencyKind.AstralKey:
                    wallet.AddKeys(doubled ? amount + 1 : amount);
                    break;
                case CurrencyKind.ShatterSpark:
                    wallet.AddShatterSparks(doubled ? amount + 1 : amount);
                    break;
                case CurrencyKind.GoldenKey:
                    wallet.GrantGoldenKey();
                    CosmicModalUIController.Instance?.ShowPickupBanner("GOLDEN ASTRAL KEY", "All Keys are unlimited for this floor!");
                    break;
                case CurrencyKind.GoldenSpark:
                    wallet.GrantGoldenSpark();
                    CosmicModalUIController.Instance?.ShowPickupBanner("GOLDEN SHATTER SPARK", "All Bombs [G] are unlimited for this floor!");
                    break;
            }

            CosmicAudioManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }
}
