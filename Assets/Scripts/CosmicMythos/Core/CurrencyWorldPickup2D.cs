using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// World pickup for Cosmic Dust, Astral Keys, or Shatter Sparks.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CurrencyWorldPickup2D : MonoBehaviour
    {
        public enum CurrencyKind { CosmicDust, AstralKey, ShatterSpark }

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

            switch (kind)
            {
                case CurrencyKind.CosmicDust:
                    wallet.AddDust(amount);
                    break;
                case CurrencyKind.AstralKey:
                    wallet.AddKeys(amount);
                    break;
                case CurrencyKind.ShatterSpark:
                    wallet.AddShatterSparks(amount);
                    break;
            }

            CosmicAudioManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }
}
