using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Mandatory 1-of-3 Hymn Draft Chest spawned by Minibosses and Floor Bosses.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HymnDraftChest2D : MonoBehaviour
    {
        [Header("Hymn Draft Pool")]
        public List<HymnAttackData> availableHymnPool = new List<HymnAttackData>();
        public int choicesToOffer = 3;
        public KeyCode interactKey = KeyCode.F;

        [Header("Draft UI References")]
        public GameObject draftUIPanel;
        public Transform cardContainer;
        public GameObject hymnChoiceCardPrefab;

        private bool _isOpened;
        private bool _playerInRange;
        private HymnDeckController _targetDeck;
        private List<HymnAttackData> _rolledChoices = new List<HymnAttackData>();

        private void Update()
        {
            if (_playerInRange && !_isOpened && Input.GetKeyDown(interactKey))
            {
                OpenDraftChest();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                _targetDeck = other.GetComponent<HymnDeckController>();
                if (!_isOpened) InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Open Hymn Draft Chest");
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

        public void OpenDraftChest()
        {
            if (_isOpened || _targetDeck == null || availableHymnPool.Count == 0) return;

            var validPool = availableHymnPool.Where(h => h != null).Distinct().ToList();
            var unowned = validPool.Where(h => !_targetDeck.HasHymnOrUpgrade(h)).OrderBy(_ => Random.value).ToList();
            var upgradeable = validPool.Where(h => h.upgradedVersion != null && _targetDeck.FindSlotIndex(h) >= 0).OrderBy(_ => Random.value).ToList();
            var fallback = validPool.OrderBy(_ => Random.value).ToList();

            _rolledChoices = new List<HymnAttackData>();
            AddDistinctChoices(unowned);
            AddDistinctChoices(upgradeable);
            AddDistinctChoices(fallback);

            if (_rolledChoices.Count == 0) return;

            if (draftUIPanel == null || cardContainer == null || hymnChoiceCardPrefab == null)
            {
                if (CosmicModalUIController.Instance != null && CosmicModalUIController.Instance.OpenHymnDraft(_rolledChoices, SelectHymn))
                {
                    return;
                }

                // Fallback if no UI exists in scene
                SelectHymn(_rolledChoices[0]);
                return;
            }

            PopulateDraftUI();
            draftUIPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        private void PopulateDraftUI()
        {
            foreach (Transform child in cardContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (HymnAttackData hymn in _rolledChoices)
            {
                HymnAttackData choice = hymn;
                GameObject cardObj = Instantiate(hymnChoiceCardPrefab, cardContainer);

                Image art = cardObj.transform.Find("CardArt")?.GetComponent<Image>();
                if (art != null && choice.cardArt != null) art.sprite = choice.cardArt;

                TextMeshProUGUI title = cardObj.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
                if (title != null) title.text = choice.hymnName;

                TextMeshProUGUI stats = cardObj.transform.Find("MultiplierText")?.GetComponent<TextMeshProUGUI>();
                if (stats != null)
                {
                    string chargeInfo = choice.maxCharges > 0 ? $" | {choice.maxCharges} Charges" : " | Uncharged";
                    stats.text = $"Power: x{choice.powerMultiplier:F1}{chargeInfo}";
                }

                TextMeshProUGUI devotionText = cardObj.transform.Find("DevotionText")?.GetComponent<TextMeshProUGUI>();
                if (devotionText != null)
                {
                    devotionText.text = FormatDevotionGrants(choice.devotionGrants);
                }

                Button selectBtn = cardObj.transform.Find("SelectButton")?.GetComponent<Button>();
                if (selectBtn != null)
                {
                    selectBtn.onClick.AddListener(() => SelectHymn(choice));
                }
            }
        }

        private void AddDistinctChoices(List<HymnAttackData> source)
        {
            for (int i = 0; i < source.Count && _rolledChoices.Count < choicesToOffer; i++)
            {
                if (!_rolledChoices.Contains(source[i]))
                {
                    _rolledChoices.Add(source[i]);
                }
            }
        }

        private void SelectHymn(HymnAttackData chosenHymn)
        {
            bool ascended = chosenHymn != null
                && chosenHymn.upgradedVersion != null
                && _targetDeck.FindSlotIndex(chosenHymn) >= 0;

            _targetDeck.AddHymn(chosenHymn);
            _isOpened = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);
            if (draftUIPanel != null) draftUIPanel.SetActive(false);
            Time.timeScale = 1f;

            if (CosmicModalUIController.Instance != null && chosenHymn != null)
            {
                if (ascended)
                {
                    CosmicAudioManager.Instance?.PlaySoulFire();
                    CosmicModalUIController.Instance.ShowPickupBanner(
                        $"HYMN ASCENDED: {chosenHymn.upgradedVersion.hymnName}",
                        $"Upgraded {chosenHymn.hymnName} into its stronger form!"
                    );
                }
                else
                {
                    CosmicModalUIController.Instance.ShowPickupBanner(chosenHymn.hymnName, chosenHymn.description);
                }
            }

            if (TryGetComponent(out Collider2D col)) col.enabled = false;
        }

        private static string FormatDevotionGrants(List<GodDevotionGrant> grants)
        {
            if (grants == null || grants.Count == 0) return "No Devotion";
            return string.Join(", ", grants.Select(g => $"+{g.amount} {g.god}"));
        }
    }
}
