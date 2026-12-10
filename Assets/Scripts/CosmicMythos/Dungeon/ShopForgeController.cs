using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Floor 2+ Shop Forge allowing players to Upgrade a Hymn or Purge an unwanted Hymn for Cosmic Dust.
    /// </summary>
    public class ShopForgeController : MonoBehaviour
    {
        [Header("Floor Availability")]
        public int minimumFloorToUnlock = 2;
        public GameObject forgeAnvilVisual;
        public int upgradeCost = 25;
        public int purgeCost = 20;
        public KeyCode interactKey = KeyCode.F;

        [Header("Shop Forge UI References")]
        public GameObject forgeUIPanel;
        public Transform cardListContainer;
        public GameObject hymnForgeSlotPrefab;
        public TextMeshProUGUI dustBalanceText;

        private HymnDeckController _playerDeck;
        private RunCurrencyWallet _playerWallet;
        private bool _isForgeUnlocked;
        private bool _hasUsedServiceThisFloor;
        private bool _playerInRange;
        private GameObject _playerObj;

        public void ConfigureForFloor(int floorNumber)
        {
            _isForgeUnlocked = floorNumber >= minimumFloorToUnlock;
            _hasUsedServiceThisFloor = false;
            if (forgeAnvilVisual != null)
            {
                forgeAnvilVisual.SetActive(_isForgeUnlocked);
            }
        }

        private void Update()
        {
            if (_playerInRange && _isForgeUnlocked && !_hasUsedServiceThisFloor && Input.GetKeyDown(interactKey))
            {
                OpenForgeUI(_playerObj);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                _playerObj = other.gameObject;
                if (_isForgeUnlocked && !_hasUsedServiceThisFloor)
                {
                    InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Open Cosmic Forge (Upgrade / Purge)");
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

        public void OpenForgeUI(GameObject player)
        {
            if (!_isForgeUnlocked || _hasUsedServiceThisFloor || player == null) return;

            _playerDeck = player.GetComponent<HymnDeckController>();
            _playerWallet = player.GetComponent<RunCurrencyWallet>();
            if (_playerDeck == null || _playerWallet == null) return;

            if (forgeUIPanel == null)
            {
                CosmicModalUIController.Instance?.OpenShopForge(
                    _playerDeck,
                    _playerWallet,
                    upgradeCost,
                    purgeCost,
                    () => _hasUsedServiceThisFloor = true
                );
                return;
            }

            forgeUIPanel.SetActive(true);
            RefreshForgeCards();
        }

        public void CloseForgeUI()
        {
            if (forgeUIPanel != null) forgeUIPanel.SetActive(false);
        }

        private void RefreshForgeCards()
        {
            if (dustBalanceText != null)
            {
                dustBalanceText.text = $"Cosmic Dust: {_playerWallet.cosmicDust}";
            }

            if (cardListContainer == null || hymnForgeSlotPrefab == null) return;

            foreach (Transform child in cardListContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < _playerDeck.equippedHymns.Count; i++)
            {
                int slotIndex = i;
                HymnAttackData hymn = _playerDeck.equippedHymns[slotIndex].data;
                if (hymn == null) continue;

                GameObject slotObj = Instantiate(hymnForgeSlotPrefab, cardListContainer);

                TextMeshProUGUI titleText = slotObj.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
                if (titleText != null)
                {
                    titleText.text = $"{hymn.hymnName} (x{hymn.powerMultiplier:F1} Power)";
                }

                Button upgradeBtn = slotObj.transform.Find("UpgradeButton")?.GetComponent<Button>();
                if (upgradeBtn != null)
                {
                    upgradeBtn.interactable = hymn.upgradedVersion != null && _playerWallet.cosmicDust >= upgradeCost;
                    upgradeBtn.onClick.AddListener(() => OnUpgradeClicked(slotIndex));
                }

                Button purgeBtn = slotObj.transform.Find("PurgeButton")?.GetComponent<Button>();
                if (purgeBtn != null)
                {
                    purgeBtn.interactable = _playerDeck.equippedHymns.Count > 1 && _playerWallet.cosmicDust >= purgeCost;
                    purgeBtn.onClick.AddListener(() => OnPurgeClicked(slotIndex));
                }
            }
        }

        private void OnUpgradeClicked(int slotIndex)
        {
            if (!_playerWallet.TrySpendDust(upgradeCost)) return;

            if (_playerDeck.UpgradeHymn(slotIndex))
            {
                _hasUsedServiceThisFloor = true;
                CloseForgeUI();
            }
        }

        private void OnPurgeClicked(int slotIndex)
        {
            if (!_playerWallet.TrySpendDust(purgeCost)) return;

            if (_playerDeck.RemoveHymn(slotIndex))
            {
                _hasUsedServiceThisFloor = true;
                CloseForgeUI();
            }
        }
    }
}
