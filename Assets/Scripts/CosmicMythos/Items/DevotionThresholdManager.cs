using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Tracks deterministic God Devotion thresholds (e.g., 3 Devotion in a God Aspect)
    /// and awakens that God's permanent Blessing Boon once per run.
    /// </summary>
    public class DevotionThresholdManager : MonoBehaviour
    {
        [System.Serializable]
        public class DevotionBoonEntry
        {
            public GodAspect god;
            public int requiredDevotion = 3;
            public GodBlessingData boonBlessing;
        }

        public List<DevotionBoonEntry> thresholdBoons = new List<DevotionBoonEntry>();

        private readonly HashSet<GodAspect> _unlockedAspectsThisRun = new HashSet<GodAspect>();
        private HymnDeckController _deck;
        private SiblingInventory _inventory;

        private void Awake()
        {
            _deck = GetComponent<HymnDeckController>();
            _inventory = GetComponent<SiblingInventory>();
        }

        private void OnEnable()
        {
            if (_deck != null) _deck.OnDeckChanged += EvaluateThresholds;
        }

        private void OnDisable()
        {
            if (_deck != null) _deck.OnDeckChanged -= EvaluateThresholds;
        }

        private void Start()
        {
            EvaluateThresholds();
        }

        public void ResetForNewRun()
        {
            _unlockedAspectsThisRun.Clear();
        }

        public void EvaluateThresholds()
        {
            if (_deck == null || _inventory == null) return;

            for (int i = 0; i < thresholdBoons.Count; i++)
            {
                DevotionBoonEntry entry = thresholdBoons[i];
                if (entry == null || entry.god == GodAspect.None || entry.boonBlessing == null) continue;
                if (_unlockedAspectsThisRun.Contains(entry.god)) continue;

                if (_deck.GetDevotion(entry.god) >= entry.requiredDevotion)
                {
                    _unlockedAspectsThisRun.Add(entry.god);
                    _inventory.AddBlessing(entry.boonBlessing);
                }
            }
        }
    }
}
