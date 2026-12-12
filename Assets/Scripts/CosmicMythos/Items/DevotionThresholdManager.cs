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

        [Header("God Transformation Prefabs")]
        public GameObject wispMinionPrefab;

        private readonly HashSet<GodAspect> _unlockedAspectsThisRun = new HashSet<GodAspect>();
        private HymnDeckController _deck;
        private SiblingInventory _inventory;
        private CosmicHealth _health;

        public IReadOnlyCollection<GodAspect> AwakenedTransformations => _unlockedAspectsThisRun;
        public bool HasTransformation(GodAspect aspect) => _unlockedAspectsThisRun.Contains(aspect);

        private void Awake()
        {
            _deck = GetComponent<HymnDeckController>();
            _inventory = GetComponent<SiblingInventory>();
            _health = GetComponent<CosmicHealth>();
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

        public void OnRoomCleared()
        {
            if (HasTransformation(GodAspect.Death) && wispMinionPrefab != null)
            {
                CosmicWispMinion2D.SpawnSwarm(wispMinionPrefab, transform, transform.position, 2);
            }

            if (HasTransformation(GodAspect.Fate) && _deck != null)
            {
                _deck.RefillAllCharges();
            }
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
                    ActivateTransformationPerk(entry.god);
                }
            }
        }

        private void ActivateTransformationPerk(GodAspect god)
        {
            string title = GetTransformationTitle(god);
            switch (god)
            {
                case GodAspect.Death:
                    if (wispMinionPrefab != null)
                    {
                        CosmicWispMinion2D.SpawnSwarm(wispMinionPrefab, transform, transform.position, 4);
                    }
                    break;
                case GodAspect.Life:
                    _health?.IncreaseMaxHealth(25f, true);
                    break;
                case GodAspect.Elements:
                    _health?.Heal(15f);
                    _health?.AddSoulFire(15f);
                    break;
                case GodAspect.Fate:
                    _deck?.RefillAllCharges();
                    break;
                case GodAspect.Dreams:
                    _health?.IncreaseMaxSoulFire(25f, true);
                    break;
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.88f, 0.35f), 20, 6f, 0.5f, 0.34f);
            CosmicUnlockTracker.TryUnlock(CosmicUnlockId.GodTransformation);
            CosmicModalUIController.Instance?.ShowPickupBanner(
                $"TRANSFORMATION: {title}",
                $"Ascended through {god} Devotion!"
            );
        }

        public static string GetTransformationTitle(GodAspect god)
        {
            switch (god)
            {
                case GodAspect.Life: return "Avatar of the Sun";
                case GodAspect.Death: return "Lord of the First Tear";
                case GodAspect.Elements: return "Living Symphony";
                case GodAspect.Fate: return "Weaver of Destiny";
                case GodAspect.Dreams: return "Astral Sovereign";
                default: return god.ToString();
            }
        }
    }
}
