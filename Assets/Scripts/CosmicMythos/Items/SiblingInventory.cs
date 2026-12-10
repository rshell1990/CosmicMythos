using System;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Stores collected passive Relics and granted God Blessings, recomputing active modules
    /// and SiblingStats whenever an item or blessing is acquired.
    /// </summary>
    public class SiblingInventory : MonoBehaviour
    {
        [Header("Collected Relics & Blessings")]
        public List<EmotionItemData> collectedRelics = new List<EmotionItemData>();
        public List<GodBlessingData> grantedBlessings = new List<GodBlessingData>();

        public List<ProjectileBehaviorModule> ActiveModules { get; private set; } = new List<ProjectileBehaviorModule>();

        public event Action OnInventoryChanged;

        private SiblingStats _stats;
        private PixieHolder _pixieHolder;
        private CosmicHealth _health;

        private void Awake()
        {
            _stats = GetComponent<SiblingStats>();
            _pixieHolder = GetComponent<PixieHolder>();
            _health = GetComponent<CosmicHealth>();
            RebuildModulesAndStats();
        }

        public void AddRelic(EmotionItemData newRelic)
        {
            if (newRelic == null) return;
            collectedRelics.Add(newRelic);

            if (newRelic.extraPixieSlots > 0 && _pixieHolder != null)
            {
                _pixieHolder.ExpandPixieCapacity(newRelic.extraPixieSlots);
            }

            if (_health != null)
            {
                if (newRelic.maxSoulFireBonus != 0f)
                {
                    _health.IncreaseMaxSoulFire(newRelic.maxSoulFireBonus);
                }
                if (newRelic.soulFireOnPickup > 0f)
                {
                    _health.AddSoulFire(newRelic.soulFireOnPickup);
                }
            }

            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();

            CosmicModalUIController.Instance?.ShowPickupBanner(newRelic.itemName, newRelic.loreDescription);
        }

        public void AddBlessing(GodBlessingData blessing)
        {
            if (blessing == null) return;
            grantedBlessings.Add(blessing);

            if (_health != null && blessing.soulFireGranted > 0f)
            {
                _health.AddSoulFire(blessing.soulFireGranted);
            }

            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();

            CosmicModalUIController.Instance?.ShowPickupBanner(blessing.blessingName, blessing.description);
        }

        public void ResetForNewRun()
        {
            collectedRelics.Clear();
            grantedBlessings.Clear();
            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();
        }

        private void RebuildModulesAndStats()
        {
            ActiveModules.Clear();

            for (int i = 0; i < collectedRelics.Count; i++)
            {
                EmotionItemData item = collectedRelics[i];
                if (item == null || item.behaviorModules == null) continue;

                for (int m = 0; m < item.behaviorModules.Count; m++)
                {
                    ProjectileBehaviorModule mod = item.behaviorModules[m];
                    if (mod != null && !ActiveModules.Contains(mod))
                    {
                        ActiveModules.Add(mod);
                    }
                }
            }

            for (int i = 0; i < grantedBlessings.Count; i++)
            {
                GodBlessingData blessing = grantedBlessings[i];
                if (blessing == null || blessing.grantedModules == null) continue;

                for (int m = 0; m < blessing.grantedModules.Count; m++)
                {
                    ProjectileBehaviorModule mod = blessing.grantedModules[m];
                    if (mod != null && !ActiveModules.Contains(mod))
                    {
                        ActiveModules.Add(mod);
                    }
                }
            }

            if (_stats != null)
            {
                _stats.RecalculateStats();
            }
        }
    }
}
