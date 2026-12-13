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
        public IReadOnlyCollection<string> DiscoveredSynergies => _discoveredThisRun;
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
            bool hasChainArc = HasModule<ChainArcModule>();
            bool hasOrbit = HasModule<OrbitingTearModule>();
            bool hasCritTooth = HasModule<CriticalToothModule>();
            bool hasDustOnHit = HasModule<DustOnHitModule>();
            bool hasProptosis = HasModule<ProptosisModule>();
            bool hasBoomerang = HasModule<BoomerangReturnModule>();
            bool hasVenom = HasModule<VenomTearModule>();
            bool hasBlightCloud = HasModule<BlightCloudModule>();
            bool hasFear = HasModule<FearTearModule>();
            bool hasMagnet = HasModule<MagnetPullModule>();
            bool hasGodhead = HasModule<GodheadAuraModule>();
            bool hasCross = HasModule<CrossVolleyModule>();
            bool hasCoal = HasModule<CoalScalingModule>();
            bool hasHolyLight = HasModule<HolyLightBeamModule>();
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

            if (hasChainArc && hasStarTear)
                TryDiscover("Storm of Tilde", "Electric starlight arcs bridge your fallen tears!");

            if (hasOrbit && hasSplit)
                TryDiscover("Orbital Tempest", "Swirling shard halos orbit you in endless rings!");

            if (hasCritTooth && hasSplit)
                TryDiscover("32-Tooth Barrage", "Splitting tears erupt into cascades of critical crimson fangs!");

            if (hasCritTooth && hasHoming)
                TryDiscover("Guided Execution", "Homing trajectories snap lethal critical fangs onto targets!");

            if (hasCritTooth && hasDustOnHit)
                TryDiscover("Blood & Gold", "Critical fang impacts shower the arena with Cosmic Dust!");

            if (hasProptosis && (hasSplit || hasCritTooth))
                TryDiscover("Point-Blank Singularity", "Massive close-range shards obliterate everything in reach!");

            if (hasBoomerang && (hasHoming || hasOrbit))
                TryDiscover("Lunar Whip", "Returning boomerang trajectories whip back across enemies!");

            if (hasVenom && hasBlightCloud)
                TryDiscover("Cosmic Plague", "Venomous tears melt foes inside lingering blight clouds!");

            if (hasFear && hasCritTooth)
                TryDiscover("Dread Fang", "Terrifying crimson fangs scatter panicked enemies!");

            if (hasMagnet && (hasOrbit || hasSplit))
                TryDiscover("Gravitational Vortex", "Magnetic shard streams yank enemies into spinning orbits!");

            if (hasMagnet && hasBlightCloud)
                TryDiscover("Magnetic Plague", "Attractor tears drag foes straight into lethal blight clouds!");

            if (hasGodhead && (hasHoming || hasOrbit))
                TryDiscover("Angelic Halo", "Golden sun-halo tears track enemies and burn everything nearby!");

            if (hasCross && (hasPillarBeamCard || hasSplit))
                TryDiscover("Fourfold Judgement", "Cardinal cross-volleys unleash devastating 4-way cosmic barrages!");

            if (hasCoal && (hasBoomerang || hasOrbit))
                TryDiscover("Supernova Coal", "Orbiting and boomerang tears grow to colossal burning scale!");

            if (hasHolyLight && (hasCritTooth || hasChainArc))
                TryDiscover("Celestial Inquisition", "Holy sky-pillars rain down alongside arcs and critical fangs!");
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
