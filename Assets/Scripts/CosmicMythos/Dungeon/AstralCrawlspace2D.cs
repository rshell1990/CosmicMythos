using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style hidden Crawlspace Trapdoor ("Starlight Rift") uncovered beneath shattered rocks:
    /// Once per floor, interacting [F] pulls up a subterranean Relic Pedestal and bonus supplies.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AstralCrawlspace2D : MonoBehaviour
    {
        public static int CrawlspacesThisFloor = 0;

        [Header("Subterranean Vault Loot")]
        public GameObject relicPedestalPrefab;
        public List<GameObject> bonusSupplyPrefabs = new List<GameObject>();
        public KeyCode interactKey = KeyCode.F;

        private bool _claimed;
        private bool _playerInRange;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (_playerInRange && !_claimed && Input.GetKeyDown(interactKey))
            {
                ClaimCrawlspace();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            if (!_claimed)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Reach into Starlight Rift (Crawlspace Relic)");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void ClaimCrawlspace()
        {
            if (_claimed) return;
            _claimed = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 0.92f, 1f), 18, 5.5f, 0.42f, 0.3f);

            if (relicPedestalPrefab != null)
            {
                Instantiate(relicPedestalPrefab, transform.position, Quaternion.identity, transform.parent);
            }

            if (bonusSupplyPrefabs != null && bonusSupplyPrefabs.Count > 0)
            {
                GameObject drop = bonusSupplyPrefabs[Random.Range(0, bonusSupplyPrefabs.Count)];
                if (drop != null)
                {
                    Instantiate(drop, transform.position + Vector3.up * 0.9f, Quaternion.identity, transform.parent);
                }
            }

            CosmicModalUIController.Instance?.ShowPickupBanner("STARLIGHT RIFT", "Discovered a hidden crawlspace Relic beneath the crust!");
            Destroy(gameObject);
        }
    }
}
