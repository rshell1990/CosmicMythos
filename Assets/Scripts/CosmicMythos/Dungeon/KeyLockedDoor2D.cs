using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Key-Locked doorway (e.g., Floor 2+ Relic/Treasure Room door).
    /// Consumes 1 Astral Key when the player walks up to it.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class KeyLockedDoor2D : MonoBehaviour
    {
        public GameObject unlockVFXPrefab;
        private bool _isUnlocked;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryUnlock(collision.gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryUnlock(other.gameObject);
        }

        private void TryUnlock(GameObject candidate)
        {
            if (_isUnlocked || !candidate.CompareTag("Player")) return;

            RunCurrencyWallet wallet = candidate.GetComponent<RunCurrencyWallet>();
            if (wallet == null || !wallet.TryUseKey()) return;

            _isUnlocked = true;
            if (unlockVFXPrefab != null)
            {
                Instantiate(unlockVFXPrefab, transform.position, Quaternion.identity);
            }
            gameObject.SetActive(false);
        }
    }
}
