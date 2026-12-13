using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Restock/Reroll machine: pay Cosmic Dust [F] (or bomb with a Shatter Spark)
    /// to reroll Shop pedestals or Relic Room pedestals in the current room.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShopRerollAltar2D : MonoBehaviour
    {
        public int rerollDustCost = 5;
        public bool canJamAfterUse = false;
        [Range(0f, 1f)] public float jamChance = 0.28f;
        public KeyCode interactKey = KeyCode.F;
        public TextMeshPro worldLabel;

        private bool _playerInRange;
        private bool _isJammed;
        private int _usesCount;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            UpdateLabel();
        }

        private void Update()
        {
            if (_playerInRange && !_isJammed && Input.GetKeyDown(interactKey))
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
                if (!_isJammed)
                {
                    InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Reroll Pedestals ({rerollDustCost} Dust)");
                }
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
            if (_isJammed || _playerObj == null) return;
            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || !wallet.TrySpendDust(rerollDustCost)) return;

            RerollAllPedestalsInRoom();
            rerollDustCost += 3; // Escalates slightly per use like Isaac's Restock Machine

            if (canJamAfterUse && _usesCount > 0 && Random.value <= jamChance)
            {
                _isJammed = true;
                InteractionPromptHUD.Instance?.HidePrompt(this);
                CosmicModalUIController.Instance?.ShowPickupBanner("Restock Machine Jammed!", "The reroll gears lock up in sparks.");
            }

            UpdateLabel();
        }

        public void RerollAllPedestalsInRoom()
        {
            if (_isJammed) return;
            _usesCount++;

            Vector3 roomCenter = transform.parent != null ? transform.parent.position : transform.position;
            ActiveRelicHolder.RerollPedestalsInRange(roomCenter, 16f);
            CosmicAudioManager.Instance?.PlaySoulFire();
        }

        private void UpdateLabel()
        {
            if (worldLabel != null)
            {
                worldLabel.text = _isJammed
                    ? "Reroll Jammed"
                    : $"Reroll [F]\n({rerollDustCost} Dust)";
            }
        }
    }
}
