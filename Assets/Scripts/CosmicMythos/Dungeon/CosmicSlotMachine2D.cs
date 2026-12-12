using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Slot Machine ("Wheel of Fate"):
    /// Costs 2 Cosmic Dust per spin via [F] for Dust jackpots, Hearts, Keys, Capsules,
    /// Wisps, or an eventual jackpot Relic explosion. Bombable with [G] for quick Dust/Keys.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CosmicSlotMachine2D : MonoBehaviour
    {
        [Header("Spin Settings")]
        public int dustCostPerSpin = 2;
        public int minSpinsBeforeJackpot = 6;
        public int maxSpinsBeforeJackpot = 10;
        public KeyCode interactKey = KeyCode.F;

        [Header("Payout Prefabs")]
        public GameObject dustPrefab;
        public GameObject heartPrefab;
        public GameObject soulFirePrefab;
        public GameObject keyPrefab;
        public GameObject sparkPrefab;
        public GameObject capsulePrefab;
        public GameObject relicPedestalPrefab;
        public GameObject wispAllyPrefab;
        public GameObject ambushEnemyPrefab;

        private int _spinsDone;
        private int _jackpotSpinThreshold;
        private bool _destroyed;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _jackpotSpinThreshold = Random.Range(minSpinsBeforeJackpot, maxSpinsBeforeJackpot + 1);
        }

        private void Update()
        {
            if (_playerInRange && !_destroyed && Input.GetKeyDown(interactKey))
            {
                TrySpin();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;
            if (!_destroyed)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Spin Wheel of Fate (-{dustCostPerSpin} Dust)");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void TrySpin()
        {
            if (_destroyed || _playerObj == null) return;
            if (!_playerObj.TryGetComponent(out RunCurrencyWallet wallet) || !wallet.TrySpendDust(dustCostPerSpin))
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", $"Need {dustCostPerSpin} Cosmic Dust to spin.");
                return;
            }

            _spinsDone++;
            CosmicAudioManager.Instance?.PlayPickup();

            float fortune = _playerObj.TryGetComponent(out SiblingStats stats) ? Mathf.Max(0f, stats.Fortune) : 0f;
            float jackpotChance = Mathf.Clamp(0.08f + fortune * 0.025f, 0.08f, 0.35f);

            if (_spinsDone >= _jackpotSpinThreshold || Random.value <= jackpotChance)
            {
                TriggerJackpotExplosion();
                return;
            }

            float roll = Random.value;
            if (roll < 0.28f)
            {
                SpawnDrops(dustPrefab, Random.Range(2, 4));
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", "Cosmic Dust payout!");
            }
            else if (roll < 0.45f)
            {
                SpawnDrops(soulFirePrefab != null ? soulFirePrefab : heartPrefab, 1);
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", "Vitality granted!");
            }
            else if (roll < 0.62f)
            {
                GameObject supply = Random.value > 0.5f ? keyPrefab : sparkPrefab;
                SpawnDrops(supply != null ? supply : capsulePrefab, 1);
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", "Astral supply dropped!");
            }
            else if (roll < 0.74f && wispAllyPrefab != null)
            {
                CosmicWispMinion2D.SpawnSwarm(wispAllyPrefab, _playerObj.transform, transform.position, 2);
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", "Conjured 2 Cosmic Wisps!");
            }
            else if (roll < 0.82f && ambushEnemyPrefab != null)
            {
                Instantiate(ambushEnemyPrefab, transform.position + Vector3.up * 1.1f, Quaternion.identity, transform.parent);
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", "Ambush! Void Husk awakened!");
            }
            else
            {
                CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, Color.gray);
                CosmicModalUIController.Instance?.ShowPickupBanner("Wheel of Fate", "No match... spin again!");
            }
        }

        private void TriggerJackpotExplosion()
        {
            _destroyed = true;
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.88f, 0.35f), 20, 6.5f, 0.42f, 0.32f);
            InteractionPromptHUD.Instance?.HidePrompt(this);

            if (relicPedestalPrefab != null)
            {
                Instantiate(relicPedestalPrefab, transform.position, Quaternion.identity, transform.parent);
            }
            SpawnDrops(dustPrefab, 3);
            CosmicModalUIController.Instance?.ShowPickupBanner("WHEEL JACKPOT!", "Fate's machine shattered into a Relic!");
            Destroy(gameObject);
        }

        public void BombDestroy()
        {
            if (_destroyed) return;
            _destroyed = true;

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.85f, 0.8f, 0.5f), 14, 5f, 0.35f, 0.25f);
            InteractionPromptHUD.Instance?.HidePrompt(this);

            SpawnDrops(dustPrefab, Random.Range(2, 5));
            if (keyPrefab != null) SpawnDrops(keyPrefab, 1);
            Destroy(gameObject);
        }

        private void SpawnDrops(GameObject prefab, int count)
        {
            if (prefab == null) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(0.55f, 1.05f);
                Instantiate(prefab, (Vector2)transform.position + offset, Quaternion.identity, transform.parent);
            }
        }
    }
}
