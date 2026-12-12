using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 2D Relic pedestal/pickup for Relic Rooms and Boss drops.
    /// Optionally requires 1 Astral Key from RunCurrencyWallet to unlock.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class RelicWorldPickup2D : MonoBehaviour
    {
        [Header("Relic Selection")]
        public EmotionItemData fixedRelic;
        public List<EmotionItemData> randomRelicPool = new List<EmotionItemData>();

        [Header("Key Requirement (Relic Room)")]
        public bool requiresAstralKey = false;
        public KeyCode interactKey = KeyCode.F;

        [Header("Visuals & Choice Pedestals")]
        public SpriteRenderer iconRenderer;
        public TextMeshPro worldLabel;
        public List<RelicWorldPickup2D> linkedChoices = new List<RelicWorldPickup2D>();
        [HideInInspector] public bool suppressBonusChoiceSpawn;

        private EmotionItemData _resolvedRelic;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Start()
        {
            if (fixedRelic != null)
            {
                _resolvedRelic = fixedRelic;
            }
            else if (randomRelicPool != null && randomRelicPool.Count > 0)
            {
                _resolvedRelic = PickUnownedRelic(null);
            }

            RefreshVisuals();

            if (requiresAstralKey && !suppressBonusChoiceSpawn && linkedChoices.Count == 0 && SiblingInventory.HasBonusChoiceActive)
            {
                SpawnBonusChoicePartner();
            }
        }

        private void SpawnBonusChoicePartner()
        {
            Vector3 basePos = transform.position;
            transform.position = basePos + Vector3.left * 0.85f;
            GameObject partnerObj = Instantiate(gameObject, basePos + Vector3.right * 0.85f, Quaternion.identity, transform.parent);
            if (partnerObj.TryGetComponent(out RelicWorldPickup2D partner))
            {
                partner.suppressBonusChoiceSpawn = true;
                partner.fixedRelic = null;
                partner.linkedChoices = new List<RelicWorldPickup2D> { this };
                linkedChoices.Add(partner);
            }
        }

        public void RerollRelic()
        {
            if (randomRelicPool == null || randomRelicPool.Count == 0) return;

            EmotionItemData previous = _resolvedRelic;
            _resolvedRelic = PickUnownedRelic(previous);

            fixedRelic = _resolvedRelic;
            RefreshVisuals();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.65f, 0.92f, 1f), 10, 4f, 0.32f, 0.26f);
        }

        private EmotionItemData PickUnownedRelic(EmotionItemData exclude)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            SiblingInventory inv = player != null ? player.GetComponent<SiblingInventory>() : null;

            List<EmotionItemData> candidates = new List<EmotionItemData>();
            for (int i = 0; i < randomRelicPool.Count; i++)
            {
                EmotionItemData entry = randomRelicPool[i];
                if (entry == null || entry == exclude) continue;
                if (inv == null || !inv.HasRelic(entry))
                {
                    candidates.Add(entry);
                }
            }

            if (candidates.Count > 0)
            {
                return candidates[Random.Range(0, candidates.Count)];
            }

            // Fallback if all pool items are already owned
            for (int attempt = 0; attempt < 5; attempt++)
            {
                EmotionItemData candidate = randomRelicPool[Random.Range(0, randomRelicPool.Count)];
                if (candidate != null && (candidate != exclude || randomRelicPool.Count == 1))
                {
                    return candidate;
                }
            }

            return randomRelicPool[0];
        }

        private void RefreshVisuals()
        {
            bool blind = FloorCurseManager.IsBlindCurseActive;
            if (iconRenderer != null && _resolvedRelic != null && _resolvedRelic.icon != null)
            {
                iconRenderer.sprite = _resolvedRelic.icon;
                iconRenderer.color = blind ? new Color(0.18f, 0.14f, 0.25f, 1f) : Color.white;
            }
            if (worldLabel != null && _resolvedRelic != null)
            {
                worldLabel.text = blind
                    ? "???"
                    : (requiresAstralKey ? $"{_resolvedRelic.itemName}\n[F] (1 Key)" : _resolvedRelic.itemName);
            }
        }

        private void Update()
        {
            if (requiresAstralKey && _playerInRange && Input.GetKeyDown(interactKey))
            {
                TryClaim(_playerObj);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = true;
            _playerObj = other.gameObject;

            if (!requiresAstralKey)
            {
                TryClaim(_playerObj);
            }
            else if (_resolvedRelic != null)
            {
                string displayName = FloorCurseManager.IsBlindCurseActive ? "???" : _resolvedRelic.itemName;
                InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Unlock {displayName} (1 Astral Key)");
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

        private void TryClaim(GameObject player)
        {
            if (player == null || _resolvedRelic == null) return;

            if (requiresAstralKey)
            {
                RunCurrencyWallet wallet = player.GetComponent<RunCurrencyWallet>();
                if (wallet == null || !wallet.TryUseKey()) return;
            }

            if (player.TryGetComponent(out SiblingInventory inventory))
            {
                inventory.AddRelic(_resolvedRelic);
                for (int i = 0; i < linkedChoices.Count; i++)
                {
                    if (linkedChoices[i] != null && linkedChoices[i] != this)
                    {
                        CosmicVFXSpawner.Instance?.SpawnHitSparks(linkedChoices[i].transform.position, new Color(0.55f, 0.85f, 1f));
                        Destroy(linkedChoices[i].gameObject);
                    }
                }
                Destroy(gameObject);
            }
        }
    }
}
