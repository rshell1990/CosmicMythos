using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Fortune Telling Machine ("Oracle of Tilde ~"):
    /// Accepts Cosmic Dust via [F] to reveal cosmic lore fragments of the Mother and 5 Siblings,
    /// with a chance to grant Soul Fire, an Echo, or a companion Pixie before breaking.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FortuneAltar2D : MonoBehaviour
    {
        [Header("Cost & Limits")]
        public int dustCost = 2;
        public int maxUses = 5;
        public KeyCode interactKey = KeyCode.F;

        [Header("Rewards")]
        [Range(0f, 1f)] public float supplyChance = 0.55f;
        public List<GameObject> supplyPrefabs = new List<GameObject>();
        public GameObject pixieWorldPrefab;
        public List<PixieData> pixiePool = new List<PixieData>();

        private static readonly string[] Fortunes =
        {
            "99 billion years of silence birthed the five pillars.",
            "Her heart became the planet ~; her longing became the Sun.",
            "From Death's first sorrow, the darkness learned to shine.",
            "Life cracked the Sun in grief, yet Death answered in starlight.",
            "Elements carved mountain and sea out of silent reverence.",
            "32 shards scatter wide where 1 beam once stood alone.",
            "Fate binds every Hymn in an unseen golden thread.",
            "On her 100th billionth year, she smiled upon her children."
        };

        private int _usesLeft;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _usesLeft = maxUses;
        }

        private void Update()
        {
            if (_playerInRange && _usesLeft > 0 && Input.GetKeyDown(interactKey))
            {
                ConsultOracle();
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
            if (_usesLeft <= 0)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
                return;
            }
            InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Consult Oracle of ~ ({dustCost} Dust)");
        }

        public void ConsultOracle()
        {
            if (_usesLeft <= 0 || _playerObj == null) return;

            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || !wallet.TrySpendDust(dustCost))
            {
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Silent Oracle",
                    $"Offer {dustCost} Cosmic Dust to hear the Mother's memory."
                );
                return;
            }

            _usesLeft--;
            string line = Fortunes[Random.Range(0, Fortunes.Length)];
            CosmicAudioManager.Instance?.PlayCardCycle();
            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.82f, 0.65f, 1f));
            CosmicModalUIController.Instance?.ShowPickupBanner("Whisper of ~", line);

            if (Random.value <= supplyChance && supplyPrefabs != null && supplyPrefabs.Count > 0)
            {
                GameObject drop = supplyPrefabs[Random.Range(0, supplyPrefabs.Count)];
                if (drop != null)
                {
                    Vector2 scatter = Random.insideUnitCircle.normalized * 1.0f;
                    Instantiate(drop, transform.position + (Vector3)scatter, Quaternion.identity, transform.parent);
                }
            }

            if (_usesLeft <= 0)
            {
                if (pixieWorldPrefab != null && Random.value <= 0.65f)
                {
                    GameObject px = Instantiate(pixieWorldPrefab, transform.position + Vector3.up * 0.25f, Quaternion.identity, transform.parent);
                    if (px.TryGetComponent(out PixiePickup2D pickup) && pixiePool != null && pixiePool.Count > 0)
                    {
                        pickup.pixieData = pixiePool[Random.Range(0, pixiePool.Count)];
                    }
                }
                InteractionPromptHUD.Instance?.HidePrompt(this);
                Destroy(gameObject, 0.15f);
                return;
            }

            RefreshPrompt();
        }
    }
}
