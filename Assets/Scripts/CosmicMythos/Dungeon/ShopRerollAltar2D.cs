using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Shop Restock/Reroll machine: pay Cosmic Dust [F] (or bomb with a Shatter Spark)
    /// to restock all ShopPedestalVending2D pedestals in the current Shop room.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShopRerollAltar2D : MonoBehaviour
    {
        public int rerollDustCost = 5;
        public KeyCode interactKey = KeyCode.F;
        public TextMeshPro worldLabel;

        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            UpdateLabel();
        }

        private void Update()
        {
            if (_playerInRange && Input.GetKeyDown(interactKey))
            {
                TryRerollShop();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                _playerObj = other.gameObject;
                InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Reroll Shop ({rerollDustCost} Dust)");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = false;
                InteractionPromptHUD.Instance?.HidePrompt(this);
            }
        }

        public void TryRerollShop()
        {
            if (_playerObj == null) return;
            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || !wallet.TrySpendDust(rerollDustCost)) return;

            RerollAllPedestalsInRoom();
            rerollDustCost += 3; // Escalates slightly per use like Isaac's Restock Machine
            UpdateLabel();
        }

        public void RerollAllPedestalsInRoom()
        {
            Transform roomRoot = transform.parent != null ? transform.parent : transform;
            ShopPedestalVending2D[] pedestals = roomRoot.GetComponentsInChildren<ShopPedestalVending2D>(true);
            for (int i = 0; i < pedestals.Length; i++)
            {
                pedestals[i].StockPedestal();
            }
        }

        private void UpdateLabel()
        {
            if (worldLabel != null)
            {
                worldLabel.text = $"Reroll Shop [F]\n({rerollDustCost} Dust)";
            }
        }
    }
}
