using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Detects named Isaac-style multi-item & Hymn synergies whenever Relics or Hymns change
    /// and celebrates the discovery with a HUD banner and Spark burst.
    /// </summary>
    public class SynergyDetector : MonoBehaviour
    {
        private readonly HashSet<string> _discoveredThisRun = new HashSet<string>();
        private SiblingInventory _inventory;
        private HymnDeckController _deck;
        private SiblingStats _stats;

        private void Awake()
        {
            _inventory = GetComponent<SiblingInventory>();
            _deck = GetComponent<HymnDeckController>();
            _stats = GetComponent<SiblingStats>();
        }

        private void OnEnable()
        {
            if (_inventory != null) _inventory.OnInventoryChanged += EvaluateSynergies;
            if (_deck != null) _deck.OnDeckChanged += EvaluateSynergies;
        }

        private void OnDisable()
        {
            if (_inventory != null) _inventory.OnInventoryChanged -= EvaluateSynergies;
            if (_deck != null) _deck.OnDeckChanged -= EvaluateSynergies;
        }

        public void ResetForNewRun()
        {
            _discoveredThisRun.Clear();
        }

        public void EvaluateSynergies()
        {
            if (_inventory == null) return;

            bool hasStarTear = HasModule<StarTearModule>();
            bool hasSolarFlare = HasModule<SolarFlareModule>();
            bool hasHoming = HasModule<HomingTearModule>();
            bool hasPierceBounce = HasModule<PiercingBounceModule>();
            bool hasWispSwarm = HasModule<CosmicWispSwarmModule>();
            bool hasSpectral = HasModule<SpectralTearModule>();
            bool hasSplit = _stats != null && _stats.SplitGenerations >= 2;

            bool hasPillarBeamCard = false;
            if (_deck != null)
            {
                for (int i = 0; i < _deck.equippedHymns.Count; i++)
                {
                    if (_deck.equippedHymns[i].data != null && _deck.equippedHymns[i].data.castStyle == HymnCastStyle.PillarBeam)
                    {
                        hasPillarBeamCard = true;
                        break;
                    }
                }
            }

            if (hasStarTear && hasSplit)
                TryDiscover("Constellation Shatter", "32-Piece tears fracture into weeping star networks!");

            if (hasSolarFlare && hasWispSwarm)
                TryDiscover("Solar Swarm", "Blazing impacts ignite foes and conjure homing Wisps!");

            if (hasHoming && hasPierceBounce)
                TryDiscover("Seeking Ricochet", "Projectiles curve toward foes, pierce, and rebound off walls!");

            if (hasSpectral && hasPillarBeamCard)
                TryDiscover("Phantom Sunbeam", "Ghostly precision pairs with the Golden Pillar ray!");
        }

        private bool HasModule<T>() where T : ProjectileBehaviorModule
        {
            for (int i = 0; i < _inventory.ActiveModules.Count; i++)
            {
                if (_inventory.ActiveModules[i] is T) return true;
            }
            return false;
        }

        private void TryDiscover(string synergyName, string subtitle)
        {
            if (!_discoveredThisRun.Add(synergyName)) return;

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 0.95f, 1f), 14, 5f, 0.4f, 0.3f);
            CosmicModalUIController.Instance?.ShowPickupBanner($"SYNERGY: {synergyName}", subtitle);
        }
    }
}
