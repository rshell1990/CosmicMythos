using System.Collections.Generic;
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

        [Header("Visuals")]
        public SpriteRenderer iconRenderer;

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
                _resolvedRelic = randomRelicPool[Random.Range(0, randomRelicPool.Count)];
            }

            if (iconRenderer != null && _resolvedRelic != null && _resolvedRelic.icon != null)
            {
                iconRenderer.sprite = _resolvedRelic.icon;
                iconRenderer.color = FloorCurseManager.IsBlindCurseActive
                    ? new Color(0.18f, 0.14f, 0.25f, 1f)
                    : Color.white;
            }
        }

        public void RerollRelic()
        {
            if (randomRelicPool == null || randomRelicPool.Count == 0) return;

            EmotionItemData previous = _resolvedRelic;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                EmotionItemData candidate = randomRelicPool[Random.Range(0, randomRelicPool.Count)];
                if (candidate != null && (candidate != previous || randomRelicPool.Count == 1))
                {
                    _resolvedRelic = candidate;
                    break;
                }
            }

            fixedRelic = _resolvedRelic;
            if (iconRenderer != null && _resolvedRelic != null && _resolvedRelic.icon != null)
            {
                iconRenderer.sprite = _resolvedRelic.icon;
                iconRenderer.color = FloorCurseManager.IsBlindCurseActive
                    ? new Color(0.18f, 0.14f, 0.25f, 1f)
                    : Color.white;
            }

            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.65f, 0.92f, 1f), 10, 4f, 0.32f, 0.26f);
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
                Destroy(gameObject);
            }
        }
    }
}
