using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Prayer Room altar in 2D: player surrenders life (bypassing i-frames) to receive a God Blessing
    /// weighted by their current Hymn Devotion tallies.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PrayerAltarController2D : MonoBehaviour
    {
        [Header("Sacrifice Cost")]
        public float healthSacrificeCost = 25f;
        public bool allowLethalSacrifice = false;
        public int maxPrayersPerAltar = 2;
        public KeyCode interactKey = KeyCode.F;

        [Header("Blessing Pool")]
        public List<GodBlessingData> allBlessings = new List<GodBlessingData>();
        [Tooltip("Extra lottery tickets added per point of matching God Devotion")]
        public int devotionWeightMultiplier = 3;

        [Header("Visuals")]
        public ParticleSystem prayerBurstVFX;

        private int _prayersUsed;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Update()
        {
            if (_playerInRange && _prayersUsed < maxPrayersPerAltar && Input.GetKeyDown(interactKey))
            {
                AttemptPrayer();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                _playerObj = other.gameObject;
                if (_prayersUsed < maxPrayersPerAltar)
                {
                    InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{interactKey}] Sacrifice {healthSacrificeCost:F0} Life for Blessing");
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

        public void AttemptPrayer()
        {
            if (_playerObj == null || allBlessings.Count == 0) return;

            CosmicHealth health = _playerObj.GetComponent<CosmicHealth>();
            SiblingInventory inventory = _playerObj.GetComponent<SiblingInventory>();
            HymnDeckController deck = _playerObj.GetComponent<HymnDeckController>();

            if (health == null || inventory == null) return;

            if (!allowLethalSacrifice && health.currentHealth <= healthSacrificeCost)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("Insufficient Life", "Need more Base Life to offer a prayer.");
                return;
            }

            health.TakeDamage(healthSacrificeCost, ignoreIFrames: true);
            _prayersUsed++;

            GodBlessingData granted = RollWeightedBlessing(deck, inventory);
            if (granted != null)
            {
                inventory.AddBlessing(granted);
                CosmicAudioManager.Instance?.PlaySoulFire();
                if (prayerBurstVFX != null) prayerBurstVFX.Play();
            }

            if (_prayersUsed >= maxPrayersPerAltar)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
            }
        }

        private GodBlessingData RollWeightedBlessing(HymnDeckController deck, SiblingInventory inventory)
        {
            List<GodBlessingData> weightedPool = new List<GodBlessingData>();

            for (int i = 0; i < allBlessings.Count; i++)
            {
                GodBlessingData blessing = allBlessings[i];
                if (blessing == null || (inventory != null && inventory.HasBlessing(blessing))) continue;

                int devotion = deck != null ? deck.GetDevotion(blessing.patronGod) : 0;
                int tickets = 1 + (devotion * devotionWeightMultiplier);

                for (int t = 0; t < tickets; t++)
                {
                    weightedPool.Add(blessing);
                }
            }

            if (weightedPool.Count == 0)
            {
                for (int i = 0; i < allBlessings.Count; i++)
                {
                    if (allBlessings[i] != null) weightedPool.Add(allBlessings[i]);
                }
            }

            if (weightedPool.Count == 0) return null;
            return weightedPool[Random.Range(0, weightedPool.Count)];
        }
    }
}
