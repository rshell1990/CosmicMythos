#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using CosmicMythos;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CosmicMythos.EditorTools
{
    /// <summary>
    /// Generates pixel-art sprites, ScriptableObjects, prefabs, and a ready-to-play
    /// 2D roguelike scene (Assets/Scenes/CosmicMythos_2DPrototype.unity) matching the visual design.
    /// </summary>
    [InitializeOnLoad]
    public static class CosmicMythosPrototypeBuilder
    {
        private const string RootFolder = "Assets/CosmicMythos";
        private const string SpriteFolder = RootFolder + "/Sprites";
        private const string DataFolder = RootFolder + "/Data";
        private const string PrefabFolder = RootFolder + "/Prefabs";
        private const string ScenePath = "Assets/Scenes/CosmicMythos_2DPrototype.unity";

        static CosmicMythosPrototypeBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || Application.isBatchMode) return;
                bool missingOutputs = !File.Exists(ScenePath) || !Directory.Exists(DataFolder) || !Directory.Exists(PrefabFolder);
                if (missingOutputs)
                {
                    BuildPlayablePrototype();
                }
            };
        }

        [MenuItem("CosmicMythos/Build Playable 2D Prototype")]
        public static void BuildPlayablePrototype()
        {
            EnsureDirectories();
            EnsureRequiredTags("Enemy", "Environment");

            // 1. Pixel-art sprites (16-bit procedural PNG library shared with Rebuild 2D Sprite Assets menu)
            CosmicPixelArtDrawers.SpriteBundle art = CosmicPixelArtDrawers.BuildAllSprites();
            Sprite islandSprite = art.island;
            Sprite bridgeSprite = art.bridge;
            Sprite barrierSprite = art.barrier;
            Sprite playerSprite = art.player;
            Sprite playerLifeSprite = art.playerLife;
            Sprite playerElementsSprite = art.playerElements;
            Sprite playerFateSprite = art.playerFate;
            Sprite playerDreamsSprite = art.playerDreams;
            Sprite pixieSprite = art.pixie;
            Sprite chaserSprite = art.chaser;
            Sprite casterSprite = art.caster;
            Sprite pulsarSprite = art.pulsar;
            Sprite bomberSprite = art.bomber;
            Sprite weaverSprite = art.weaver;
            Sprite bossSprite = art.bossSolaris;
            Sprite bossDeathSprite = art.bossDeath;
            Sprite bossElementsSprite = art.bossElements;
            Sprite bossFateSprite = art.bossFate;
            Sprite bossDreamsSprite = art.bossDreams;
            Sprite tearSprite = art.tear;
            Sprite emberSprite = art.ember;
            Sprite starNodeSprite = art.starNode;
            Sprite lavaSprite = art.lava;
            Sprite rockSprite = art.rock;
            Sprite tintedRockSprite = art.tintedRock;
            Sprite crystalPotSprite = art.crystalPot;
            Sprite spikesSprite = art.spikes;
            Sprite volatileCoreSprite = art.volatileCore;
            Sprite grimaceTurretSprite = art.grimaceTurret;
            Sprite chestSprite = art.chest;
            Sprite chestCosmicSprite = art.chestCosmic;
            Sprite chestCrimsonSprite = art.chestCrimson;
            Sprite chestSpikedSprite = art.chestSpiked;
            Sprite altarSprite = art.altar;
            Sprite diceAltarSprite = art.diceAltar;
            Sprite slotSprite = art.slotMachine;
            Sprite bloodBankSprite = art.bloodBank;
            Sprite fortuneOracleSprite = art.fortuneOracle;
            Sprite soulBrazierSprite = art.soulBrazier;
            Sprite effigySprite = art.shopkeeperEffigy;
            Sprite beggarDustSprite = art.beggarDust;
            Sprite beggarKeySprite = art.beggarKey;
            Sprite beggarBloodSprite = art.beggarBlood;
            Sprite relicSprite = art.relicPedestal;
            Sprite portalSprite = art.portal;
            Sprite crawlspaceSprite = art.crawlspace;
            Sprite heartSprite = art.heart;
            Sprite dustSprite = art.dust;
            Sprite keySprite = art.key;
            Sprite sparkSprite = art.spark;
            Sprite soulFireSprite = art.soulFire;
            Sprite voidAshSprite = art.voidAsh;
            Sprite batterySprite = art.battery;
            Sprite capsuleSprite = art.capsule;
            Sprite echoRunestoneSprite = art.echoRunestone;
            Sprite uiWhiteSprite = art.uiWhite;
            Sprite uiVignetteSprite = art.uiVignette;
            Sprite uiCardFrameSprite = art.uiCardFrame;
            Sprite cardArtFallback = art.cardFallback;
            Sprite cardSolarArt = art.cardSolar;
            Sprite cardChoirArt = art.cardChoir;
            Sprite cardThreadArt = art.cardThread;
            Sprite cardMirageArt = art.cardMirage;
            Sprite cardBeamArt = art.cardBeam;
            Sprite cardNovaArt = art.cardNova;
            Sprite cardOrbArt = art.cardOrb;
            Sprite relicCrownSprite = art.relicCrown;
            Sprite relicBladeFangSprite = art.relicBladeFang;
            Sprite relicOrbEyeSprite = art.relicOrbEye;
            Sprite relicPrismSprite = art.relicPrism;
            Sprite relicRingHaloSprite = art.relicRingHalo;
            Sprite relicScrollTomeSprite = art.relicScrollTome;
            Sprite relicMantleCloakSprite = art.relicMantleCloak;
            Sprite relicPhialFlaskSprite = art.relicPhialFlask;
            Sprite relicSunCoreSprite = art.relicSunCore;
            Sprite relicPillarScepterSprite = art.relicPillarScepter;
            Sprite relicCoinSealSprite = art.relicCoinSeal;
            Sprite relicSkullMaskSprite = art.relicSkullMask;
            Sprite blightCloudSprite = art.blightCloud;
            Sprite sunlitSickleSprite = art.sunlitSickle;
            Sprite sacrificePadSprite = art.sacrificePad;
            Sprite godPactAltarSprite = art.godPactAltar;
            Sprite challengeAltarSprite = art.challengeAltar;
            Sprite bossRushAltarSprite = art.bossRushAltar;
            Sprite angelStatueSprite = art.angelStatue;
            Sprite minibossEchoSprite = art.minibossEcho;

            Material beamMat = CreateBeamMaterial();

            // 2. ScriptableObject Data Assets
            var starTearMod = CreateOrReplaceAsset<StarTearModule>(DataFolder + "/Module_StarTearTrail.asset");
            starTearMod.spawnChance = 1.0f;

            var solarFlareMod = CreateOrReplaceAsset<SolarFlareModule>(DataFolder + "/Module_SolarFlareAoE.asset");
            solarFlareMod.explosionRadius = 2.4f;
            solarFlareMod.burnDamageMultiplier = 0.5f;

            var homingMod = CreateOrReplaceAsset<HomingTearModule>(DataFolder + "/Module_HomingTear.asset");
            homingMod.searchRadius = 5.5f;
            homingMod.turnSpeedDegreesPerSec = 280f;

            var pierceBounceMod = CreateOrReplaceAsset<PiercingBounceModule>(DataFolder + "/Module_PiercingBounce.asset");
            pierceBounceMod.extraPierces = 2;
            pierceBounceMod.extraWallBounces = 2;

            var wispSwarmMod = CreateOrReplaceAsset<CosmicWispSwarmModule>(DataFolder + "/Module_CosmicWispSwarm.asset");
            wispSwarmMod.spawnChanceOnHit = 0.35f;
            wispSwarmMod.wispsPerTrigger = 1;

            var spectralMod = CreateOrReplaceAsset<SpectralTearModule>(DataFolder + "/Module_SpectralTear.asset");
            spectralMod.spectralAlpha = 0.68f;

            var chainArcMod = CreateOrReplaceAsset<ChainArcModule>(DataFolder + "/Module_ChainArc.asset");
            chainArcMod.chainRadius = 4.5f;
            chainArcMod.maxChainTargets = 2;
            chainArcMod.chainDamageMultiplier = 0.48f;

            var orbitingTearMod = CreateOrReplaceAsset<OrbitingTearModule>(DataFolder + "/Module_OrbitingTear.asset");
            orbitingTearMod.targetOrbitRadius = 2.35f;
            orbitingTearMod.orbitAngularDegreesPerSec = 260f;

            var blightCloudMod = CreateOrReplaceAsset<BlightCloudModule>(DataFolder + "/Module_BlightCloud.asset");
            blightCloudMod.spawnOnExpireChance = 0.45f;

            var dustOnHitMod = CreateOrReplaceAsset<DustOnHitModule>(DataFolder + "/Module_DustOnHit.asset");
            dustOnHitMod.dropChanceOnHit = 0.14f;

            var burstOnKillMod = CreateOrReplaceAsset<BurstOnKillModule>(DataFolder + "/Module_BurstOnKill.asset");
            burstOnKillMod.burstCount = 6;
            burstOnKillMod.damageMultiplier = 0.55f;

            var critToothMod = CreateOrReplaceAsset<CriticalToothModule>(DataFolder + "/Module_CriticalTooth.asset");
            critToothMod.baseCritChance = 0.14f;
            critToothMod.fortuneScalingPerPoint = 0.05f;
            critToothMod.critDamageMultiplier = 2.8f;

            var proptosisMod = CreateOrReplaceAsset<ProptosisModule>(DataFolder + "/Module_Proptosis.asset");
            proptosisMod.closeRangeDamageMultiplier = 2.1f;
            proptosisMod.farRangeDamageMultiplier = 0.35f;
            proptosisMod.initialScaleMultiplier = 1.55f;

            var boomerangMod = CreateOrReplaceAsset<BoomerangReturnModule>(DataFolder + "/Module_BoomerangReturn.asset");
            boomerangMod.reverseAtElapsedRatio = 0.46f;
            boomerangMod.returnTurnDegreesPerSecond = 380f;

            var fearTearMod = CreateOrReplaceAsset<FearTearModule>(DataFolder + "/Module_FearTear.asset");
            fearTearMod.baseFearChance = 0.22f;
            fearTearMod.fortuneBonusPerPoint = 0.04f;
            fearTearMod.fearDuration = 2.5f;

            var venomTearMod = CreateOrReplaceAsset<VenomTearModule>(DataFolder + "/Module_VenomTear.asset");
            venomTearMod.burnDamageRatio = 0.3f;
            venomTearMod.burnDuration = 3.5f;

            var magnetPullMod = CreateOrReplaceAsset<MagnetPullModule>(DataFolder + "/Module_MagnetPull.asset");
            magnetPullMod.pullRadius = 3.6f;
            magnetPullMod.enemyPullSpeed = 2.6f;
            magnetPullMod.pickupPullSpeed = 4.5f;

            var godheadAuraMod = CreateOrReplaceAsset<GodheadAuraModule>(DataFolder + "/Module_GodheadAura.asset");
            godheadAuraMod.auraRadius = 1.85f;
            godheadAuraMod.tickInterval = 0.22f;
            godheadAuraMod.auraDamageRatio = 0.34f;

            var crossVolleyMod = CreateOrReplaceAsset<CrossVolleyModule>(DataFolder + "/Module_CrossVolley.asset");
            crossVolleyMod.baseProcChance = 0.28f;
            crossVolleyMod.fortuneScalingPerPoint = 0.05f;

            var coalScalingMod = CreateOrReplaceAsset<CoalScalingModule>(DataFolder + "/Module_CoalScaling.asset");
            coalScalingMod.damageGrowthPerSecond = 1.05f;
            coalScalingMod.scaleGrowthPerSecond = 0.65f;

            var holyLightMod = CreateOrReplaceAsset<HolyLightBeamModule>(DataFolder + "/Module_HolyLightBeam.asset");
            holyLightMod.baseProcChance = 0.16f;
            holyLightMod.fortuneBonusPerPoint = 0.05f;
            holyLightMod.pillarDamageMultiplier = 1.35f;

            var fallbackHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_FallbackStarter.asset");
            fallbackHymn.hymnName = "Fallback Starter";
            fallbackHymn.description = "Uncharged starlight bolt.";
            fallbackHymn.cardArt = cardArtFallback;
            fallbackHymn.powerMultiplier = 1.0f;
            fallbackHymn.baseRecastDelay = 0.25f;
            fallbackHymn.maxCharges = 0;
            fallbackHymn.baseProjectilesPerCast = 1;

            var weepingUpgraded = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_WeepingStar_Plus.asset");
            weepingUpgraded.hymnName = "Weeping Star+";
            weepingUpgraded.description = "5-shot constellation tear volley.";
            weepingUpgraded.cardArt = cardArtFallback;
            weepingUpgraded.powerMultiplier = 1.85f;
            weepingUpgraded.baseRecastDelay = 0.34f;
            weepingUpgraded.maxCharges = 4;
            weepingUpgraded.chargeRechargeTime = 2.0f;
            weepingUpgraded.baseProjectilesPerCast = 5;
            weepingUpgraded.spreadAngle = 10f;
            weepingUpgraded.devotionGrants = new List<GodDevotionGrant> { new GodDevotionGrant { god = GodAspect.Death, amount = 3 } };

            var weepingHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_WeepingStar.asset");
            weepingHymn.hymnName = "Weeping Star";
            weepingHymn.description = "Charged spread of weeping tears that weave Star Nodes.";
            weepingHymn.cardArt = cardArtFallback;
            weepingHymn.upgradedVersion = weepingUpgraded;
            weepingHymn.powerMultiplier = 1.5f;
            weepingHymn.baseRecastDelay = 0.38f;
            weepingHymn.maxCharges = 3;
            weepingHymn.chargeRechargeTime = 2.2f;
            weepingHymn.baseProjectilesPerCast = 5;
            weepingHymn.spreadAngle = 10f;
            weepingHymn.devotionGrants = new List<GodDevotionGrant> { new GodDevotionGrant { god = GodAspect.Death, amount = 2 } };

            var solarHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_SolarLash.asset");
            solarHymn.hymnName = "Solar Lash";
            solarHymn.description = "High-power scorching burst granting Life devotion.";
            solarHymn.cardArt = cardSolarArt;
            solarHymn.powerMultiplier = 1.8f;
            solarHymn.baseRecastDelay = 0.45f;
            solarHymn.maxCharges = 3;
            solarHymn.chargeRechargeTime = 2.5f;
            solarHymn.baseProjectilesPerCast = 3;
            solarHymn.spreadAngle = 15f;
            solarHymn.devotionGrants = new List<GodDevotionGrant> { new GodDevotionGrant { god = GodAspect.Life, amount = 2 } };

            var choirHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_ElementalChoir.asset");
            choirHymn.hymnName = "Elemental Choir";
            choirHymn.description = "Rapid elemental fan granting Elements devotion.";
            choirHymn.cardArt = cardChoirArt;
            choirHymn.powerMultiplier = 1.3f;
            choirHymn.baseRecastDelay = 0.32f;
            choirHymn.maxCharges = 4;
            choirHymn.chargeRechargeTime = 2.0f;
            choirHymn.baseProjectilesPerCast = 4;
            choirHymn.spreadAngle = 14f;
            choirHymn.devotionGrants = new List<GodDevotionGrant> { new GodDevotionGrant { god = GodAspect.Elements, amount = 1 } };

            // Additional Draftable Hymns
            var threadHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_ThreadNeedle.asset");
            threadHymn.hymnName = "Thread Needle";
            threadHymn.description = "High-velocity Fate lance with extended reach.";
            threadHymn.cardArt = cardThreadArt;
            threadHymn.powerMultiplier = 2.0f;
            threadHymn.baseRecastDelay = 0.42f;
            threadHymn.velocityMultiplier = 1.45f;
            threadHymn.reachMultiplier = 1.4f;
            threadHymn.maxCharges = 3;
            threadHymn.chargeRechargeTime = 2.1f;
            threadHymn.baseProjectilesPerCast = 2;
            threadHymn.spreadAngle = 6f;
            threadHymn.devotionGrants = new List<GodDevotionGrant> { new GodDevotionGrant { god = GodAspect.Fate, amount = 2 } };

            var mirageHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_MirageBloom.asset");
            mirageHymn.hymnName = "Mirage Bloom";
            mirageHymn.description = "Wide astral bloom granting Dreams devotion.";
            mirageHymn.cardArt = cardMirageArt;
            mirageHymn.powerMultiplier = 1.15f;
            mirageHymn.baseRecastDelay = 0.35f;
            mirageHymn.maxCharges = 4;
            mirageHymn.chargeRechargeTime = 1.8f;
            mirageHymn.baseProjectilesPerCast = 6;
            mirageHymn.spreadAngle = 16f;
            mirageHymn.devotionGrants = new List<GodDevotionGrant> { new GodDevotionGrant { god = GodAspect.Dreams, amount = 2 } };

            var pillarSurgeHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_PillarSurge.asset");
            pillarSurgeHymn.hymnName = "Pillar Surge";
            pillarSurgeHymn.description = "Cosmic shockwave nova around you; Life & Elements devotion.";
            pillarSurgeHymn.cardArt = cardNovaArt;
            pillarSurgeHymn.castStyle = HymnCastStyle.RadialNova;
            pillarSurgeHymn.beamTint = new Color(0.55f, 0.96f, 0.72f, 0.92f);
            pillarSurgeHymn.powerMultiplier = 2.2f;
            pillarSurgeHymn.baseRecastDelay = 0.5f;
            pillarSurgeHymn.maxCharges = 2;
            pillarSurgeHymn.chargeRechargeTime = 2.6f;
            pillarSurgeHymn.baseProjectilesPerCast = 3;
            pillarSurgeHymn.spreadAngle = 18f;
            pillarSurgeHymn.devotionGrants = new List<GodDevotionGrant>
            {
                new GodDevotionGrant { god = GodAspect.Life, amount = 1 },
                new GodDevotionGrant { god = GodAspect.Elements, amount = 1 }
            };

            var sunbeamHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_SunbeamRequiem.asset");
            sunbeamHymn.hymnName = "Sunbeam Requiem";
            sunbeamHymn.description = "Brimstone Pillar laser piercing enemies; Life & Fate devotion.";
            sunbeamHymn.cardArt = cardBeamArt;
            sunbeamHymn.castStyle = HymnCastStyle.PillarBeam;
            sunbeamHymn.beamTint = new Color(1f, 0.85f, 0.25f, 0.95f);
            sunbeamHymn.powerMultiplier = 2.6f;
            sunbeamHymn.baseRecastDelay = 0.55f;
            sunbeamHymn.reachMultiplier = 1.2f;
            sunbeamHymn.maxCharges = 2;
            sunbeamHymn.chargeRechargeTime = 2.5f;
            sunbeamHymn.baseProjectilesPerCast = 1;
            sunbeamHymn.spreadAngle = 12f;
            sunbeamHymn.devotionGrants = new List<GodDevotionGrant>
            {
                new GodDevotionGrant { god = GodAspect.Life, amount = 1 },
                new GodDevotionGrant { god = GodAspect.Fate, amount = 1 }
            };

            var shatterBombHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_ShatterBomb.asset");
            shatterBombHymn.hymnName = "32nd Shatter Orb";
            shatterBombHymn.description = "Explosive star orb shattering enemies & rock walls; Life & Death devotion.";
            shatterBombHymn.cardArt = cardOrbArt;
            shatterBombHymn.castStyle = HymnCastStyle.ExplosiveOrb;
            shatterBombHymn.powerMultiplier = 2.4f;
            shatterBombHymn.baseRecastDelay = 0.52f;
            shatterBombHymn.velocityMultiplier = 0.85f;
            shatterBombHymn.reachMultiplier = 0.95f;
            shatterBombHymn.maxCharges = 3;
            shatterBombHymn.chargeRechargeTime = 2.4f;
            shatterBombHymn.baseProjectilesPerCast = 1;
            shatterBombHymn.spreadAngle = 14f;
            shatterBombHymn.devotionGrants = new List<GodDevotionGrant>
            {
                new GodDevotionGrant { god = GodAspect.Life, amount = 1 },
                new GodDevotionGrant { god = GodAspect.Death, amount = 1 }
            };

            var abyssalRayHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_AbyssalRay.asset");
            abyssalRayHymn.hymnName = "Abyssal Prism Ray";
            abyssalRayHymn.description = "Triple diverging Starlight Pillar rays; Death & Dreams devotion.";
            abyssalRayHymn.cardArt = cardBeamArt;
            abyssalRayHymn.castStyle = HymnCastStyle.PillarBeam;
            abyssalRayHymn.beamTint = new Color(0.55f, 0.85f, 1f, 0.95f);
            abyssalRayHymn.powerMultiplier = 1.65f;
            abyssalRayHymn.baseRecastDelay = 0.52f;
            abyssalRayHymn.reachMultiplier = 1.15f;
            abyssalRayHymn.maxCharges = 2;
            abyssalRayHymn.chargeRechargeTime = 2.4f;
            abyssalRayHymn.baseProjectilesPerCast = 3;
            abyssalRayHymn.spreadAngle = 14f;
            abyssalRayHymn.devotionGrants = new List<GodDevotionGrant>
            {
                new GodDevotionGrant { god = GodAspect.Death, amount = 1 },
                new GodDevotionGrant { god = GodAspect.Dreams, amount = 1 }
            };

            var tectonicPulseHymn = CreateOrReplaceAsset<HymnAttackData>(DataFolder + "/Hymn_TectonicPulse.asset");
            tectonicPulseHymn.hymnName = "Tectonic Pulse";
            tectonicPulseHymn.description = "Rapid cosmic shockwave nova around you; Elements & Death devotion.";
            tectonicPulseHymn.cardArt = cardNovaArt;
            tectonicPulseHymn.castStyle = HymnCastStyle.RadialNova;
            tectonicPulseHymn.beamTint = new Color(0.62f, 0.92f, 1f, 0.92f);
            tectonicPulseHymn.powerMultiplier = 1.95f;
            tectonicPulseHymn.baseRecastDelay = 0.36f;
            tectonicPulseHymn.maxCharges = 3;
            tectonicPulseHymn.chargeRechargeTime = 2.1f;
            tectonicPulseHymn.baseProjectilesPerCast = 2;
            tectonicPulseHymn.spreadAngle = 16f;
            tectonicPulseHymn.devotionGrants = new List<GodDevotionGrant>
            {
                new GodDevotionGrant { god = GodAspect.Elements, amount = 1 },
                new GodDevotionGrant { god = GodAspect.Death, amount = 1 }
            };

            var upgradeableHymns = new List<HymnAttackData> { solarHymn, choirHymn, threadHymn, mirageHymn, pillarSurgeHymn, sunbeamHymn, shatterBombHymn, abyssalRayHymn, tectonicPulseHymn };
            for (int i = 0; i < upgradeableHymns.Count; i++)
            {
                CreateUpgradedHymn(upgradeableHymns[i]);
            }

            // Relics Pool (Isaac-style Relics with dedicated 2D icons)
            var relic32 = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_32ndCutShard.asset");
            relic32.itemName = "32-Piece Shard";
            relic32.loreDescription = "Projectiles split on impact; +3 Power.";
            relic32.icon = relicPrismSprite;
            relic32.powerBonus = 3f;
            relic32.splitGenerationBonus = 2;
            relic32.behaviorModules = new List<ProjectileBehaviorModule> { starTearMod };

            var relicSoulLantern = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SoulLantern.asset");
            relicSoulLantern.itemName = "Soul Lantern";
            relicSoulLantern.loreDescription = "Grants +25 Soul Fire and +10 Max Soul Fire.";
            relicSoulLantern.icon = soulFireSprite;
            relicSoulLantern.soulFireOnPickup = 25f;
            relicSoulLantern.maxSoulFireBonus = 10f;

            var relicSunCore = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_CrackedSunCore.asset");
            relicSunCore.itemName = "Cracked Sun Core";
            relicSunCore.loreDescription = "+5 Power, +0.25 Cadence, and Solar Flare AoE.";
            relicSunCore.icon = relicSunCoreSprite;
            relicSunCore.powerBonus = 5f;
            relicSunCore.cadenceBonus = 0.25f;
            relicSunCore.behaviorModules = new List<ProjectileBehaviorModule> { solarFlareMod };

            var relicTwinPrism = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_TwinPrism.asset");
            relicTwinPrism.itemName = "Twin Prism";
            relicTwinPrism.loreDescription = "+1 Extra Projectile and +1 Charged Multishot.";
            relicTwinPrism.icon = relicPrismSprite;
            relicTwinPrism.extraProjectiles = 1;
            relicTwinPrism.chargedMultishotBonus = 1;

            var relicLoneliness = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_MothersLoneliness.asset");
            relicLoneliness.itemName = "Mother's Loneliness";
            relicLoneliness.loreDescription = "Cursed: 1.4x Power multiplier & +25 Soul Fire.";
            relicLoneliness.icon = relicSkullMaskSprite;
            relicLoneliness.powerMultiplier = 1.4f;
            relicLoneliness.soulFireOnPickup = 25f;

            var relicPurse = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AstralPurse.asset");
            relicPurse.itemName = "Astral Purse";
            relicPurse.loreDescription = "+1 Pixie Slot, +0.2 Agility, and +1 Bonus Charge.";
            relicPurse.icon = relicCoinSealSprite;
            relicPurse.extraPixieSlots = 1;
            relicPurse.agilityBonus = 0.2f;
            relicPurse.bonusCharges = 1;

            var relicSpoon = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AstralSpoon.asset");
            relicSpoon.itemName = "Astral Spoon";
            relicSpoon.loreDescription = "Homing tears +2 Reach (Spoon Bender).";
            relicSpoon.icon = relicPillarScepterSprite;
            relicSpoon.reachBonus = 2f;
            relicSpoon.behaviorModules = new List<ProjectileBehaviorModule> { homingMod };

            var relicElastic = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_ElasticLight.asset");
            relicElastic.itemName = "Elastic Light";
            relicElastic.loreDescription = "Tears pierce 2 enemies and bounce off walls.";
            relicElastic.icon = relicRingHaloSprite;
            relicElastic.velocityBonus = 3f;
            relicElastic.behaviorModules = new List<ProjectileBehaviorModule> { pierceBounceMod };

            var relicGuardianStar = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_GuardianStar.asset");
            relicGuardianStar.itemName = "Guardian Tear";
            relicGuardianStar.loreDescription = "Orbiting star intercepts enemy shots and grants +15 Soul Fire.";
            relicGuardianStar.icon = starNodeSprite;
            relicGuardianStar.soulFireOnPickup = 15f;
            relicGuardianStar.grantsOrbitalFamiliar = true;

            var relicSisterEmber = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SisterEmber.asset");
            relicSisterEmber.itemName = "Sister Ember";
            relicSisterEmber.loreDescription = "Trailing familiar fires seeker tears; +0.1 Cadence.";
            relicSisterEmber.icon = pixieSprite;
            relicSisterEmber.cadenceBonus = 0.1f;
            relicSisterEmber.grantsShootingFamiliar = true;

            var relicMothersHive = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_MothersHive.asset");
            relicMothersHive.itemName = "Mother's Hive";
            relicMothersHive.loreDescription = "Hits conjure homing Cosmic Wisps; +2 Power, +15 Soul Fire.";
            relicMothersHive.icon = relicScrollTomeSprite;
            relicMothersHive.powerBonus = 2f;
            relicMothersHive.soulFireOnPickup = 15f;
            relicMothersHive.behaviorModules = new List<ProjectileBehaviorModule> { wispSwarmMod };

            var relicSpectralVeil = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SpectralVeil.asset");
            relicSpectralVeil.itemName = "Veil of Longing";
            relicSpectralVeil.loreDescription = "Spectral tears glide over rocks & urns; +1.5 Reach.";
            relicSpectralVeil.icon = relicMantleCloakSprite;
            relicSpectralVeil.reachBonus = 1.5f;
            relicSpectralVeil.behaviorModules = new List<ProjectileBehaviorModule> { spectralMod };

            var relicMantle = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_VeilOfGrace.asset");
            relicMantle.itemName = "Mantle of the Mother";
            relicMantle.loreDescription = "Blocks the first hit taken in every room; +10 Soul Fire.";
            relicMantle.icon = relicMantleCloakSprite;
            relicMantle.soulFireOnPickup = 10f;
            relicMantle.grantsRoomShieldMantle = true;

            var relicBroodCrown = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_BroodCrown.asset");
            relicBroodCrown.itemName = "Chorus of Dust";
            relicBroodCrown.loreDescription = "Familiars, Orbitals & Wisps deal 1.65x damage; spawns 3 Wisps.";
            relicBroodCrown.icon = relicCrownSprite;
            relicBroodCrown.powerBonus = 1f;
            relicBroodCrown.grantsFamiliarEmpower = true;
            relicBroodCrown.wispsOnPickup = 3;

            var relicLivingArc = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_LivingArc.asset");
            relicLivingArc.itemName = "Starlight Arc";
            relicLivingArc.loreDescription = "Hits discharge chain-lightning bolts onto nearby foes; +2 Velocity.";
            relicLivingArc.icon = relicPillarScepterSprite;
            relicLivingArc.velocityBonus = 2f;
            relicLivingArc.behaviorModules = new List<ProjectileBehaviorModule> { chainArcMod };

            var relicTinyCosmos = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_TinyCosmos.asset");
            relicTinyCosmos.itemName = "Tiny Planet ~";
            relicTinyCosmos.loreDescription = "Tears spiral into an orbital storm around you; +3 Reach, +1 Split.";
            relicTinyCosmos.icon = relicRingHaloSprite;
            relicTinyCosmos.reachBonus = 3f;
            relicTinyCosmos.splitGenerationBonus = 1;
            relicTinyCosmos.behaviorModules = new List<ProjectileBehaviorModule> { orbitingTearMod };

            var relicBlightCloud = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_BlightCloud.asset");
            relicBlightCloud.itemName = "Void Miasma";
            relicBlightCloud.loreDescription = "Impacts release toxic blight clouds; +1.5 Power, +0.1 Cadence.";
            relicBlightCloud.icon = relicPhialFlaskSprite;
            relicBlightCloud.powerBonus = 1.5f;
            relicBlightCloud.cadenceBonus = 0.1f;
            relicBlightCloud.behaviorModules = new List<ProjectileBehaviorModule> { blightCloudMod };

            var relicAstralGreed = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AstralGreed.asset");
            relicAstralGreed.itemName = "Crown of Greed";
            relicAstralGreed.loreDescription = "Hits knock loose Cosmic Dust; +0.15 Cadence.";
            relicAstralGreed.icon = relicCrownSprite;
            relicAstralGreed.cadenceBonus = 0.15f;
            relicAstralGreed.behaviorModules = new List<ProjectileBehaviorModule> { dustOnHitMod };

            var relicAstralLens = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AstralLens.asset");
            relicAstralLens.itemName = "Eye of Fate";
            relicAstralLens.loreDescription = "Reveals all enemy HP bars & random Burn/Chill hits; +2 Power, +1.5 Reach.";
            relicAstralLens.icon = relicOrbEyeSprite;
            relicAstralLens.powerBonus = 2f;
            relicAstralLens.reachBonus = 1.5f;
            relicAstralLens.grantsEnemyHealthBars = true;

            var relicTwinVision = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_TwinVision.asset");
            relicTwinVision.itemName = "Twin Vision";
            relicTwinVision.loreDescription = "Boss & Relic rooms offer 2 Choice Pedestals; +10 Soul Fire.";
            relicTwinVision.icon = relicOrbEyeSprite;
            relicTwinVision.soulFireOnPickup = 10f;
            relicTwinVision.grantsBonusChoicePedestal = true;

            var relicBurstTear = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_BurstTear.asset");
            relicBurstTear.itemName = "Fractured Tear";
            relicBurstTear.loreDescription = "Slaying foes erupts a 6-tear cosmic splash; +2.5 Power.";
            relicBurstTear.icon = tearSprite;
            relicBurstTear.powerBonus = 2.5f;
            relicBurstTear.behaviorModules = new List<ProjectileBehaviorModule> { burstOnKillMod };

            var relicNineLives = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_NineLives.asset");
            relicNineLives.itemName = "Nine Cuts";
            relicNineLives.loreDescription = "Grants 3 Extra Lives to defy death (revive with 50% Life + 15 Soul Fire); +10 Soul Fire.";
            relicNineLives.icon = relicSkullMaskSprite;
            relicNineLives.extraLives = 3;
            relicNineLives.soulFireOnPickup = 10f;

            var relicShatterFang = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_ShatterFang.asset");
            relicShatterFang.itemName = "Shatter Fang";
            relicShatterFang.loreDescription = "Chance (scales with Fortune) to fire 2.8x Crit Fangs; +2 Power, +1 Fortune.";
            relicShatterFang.icon = relicBladeFangSprite;
            relicShatterFang.powerBonus = 2f;
            relicShatterFang.fortuneBonus = 1f;
            relicShatterFang.behaviorModules = new List<ProjectileBehaviorModule> { critToothMod };

            var relicVoidVessel = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_VoidVessel.asset");
            relicVoidVessel.itemName = "Void Vessel";
            relicVoidVessel.loreDescription = "Grants 50 Void Ash (shatters into room novas), 1.15x Power, +1 Fortune.";
            relicVoidVessel.icon = voidAshSprite;
            relicVoidVessel.voidAshOnPickup = 50f;
            relicVoidVessel.powerMultiplier = 1.15f;
            relicVoidVessel.fortuneBonus = 1f;

            var relicOmniscience = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_MothersOmniscience.asset");
            relicOmniscience.itemName = "Mother's Omniscience";
            relicOmniscience.loreDescription = "Reveals every room on every floor (including Secret Rooms); +25 Soul Fire, +1 Fortune.";
            relicOmniscience.icon = relicOrbEyeSprite;
            relicOmniscience.grantsFullMapReveal = true;
            relicOmniscience.soulFireOnPickup = 25f;
            relicOmniscience.fortuneBonus = 1f;

            var relicSingularity = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SingularityCore.asset");
            relicSingularity.itemName = "Singularity Core";
            relicSingularity.loreDescription = "Tears spawn oversized with 2.1x Power close-up, shrinking over Reach.";
            relicSingularity.icon = relicSunCoreSprite;
            relicSingularity.powerBonus = 2f;
            relicSingularity.behaviorModules = new List<ProjectileBehaviorModule> { proptosisMod };

            var relicLunarReflection = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_LunarReflection.asset");
            relicLunarReflection.itemName = "Lunar Reflection";
            relicLunarReflection.loreDescription = "Tears whip back like boomerangs to strike twice; +2.5 Reach, +0.15 Cadence.";
            relicLunarReflection.icon = relicRingHaloSprite;
            relicLunarReflection.reachBonus = 2.5f;
            relicLunarReflection.cadenceBonus = 0.15f;
            relicLunarReflection.behaviorModules = new List<ProjectileBehaviorModule> { boomerangMod };

            var relicUnbrokenCrown = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_UnbrokenCrown.asset");
            relicUnbrokenCrown.itemName = "Crown of the Unbroken";
            relicUnbrokenCrown.loreDescription = "Grants 1.65x Power while Base Life is full; +25 Soul Fire.";
            relicUnbrokenCrown.icon = relicCrownSprite;
            relicUnbrokenCrown.grantsFullLifeDamageBonus = true;
            relicUnbrokenCrown.soulFireOnPickup = 25f;

            var relicMerchantsSeal = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_MerchantsSeal.asset");
            relicMerchantsSeal.itemName = "Merchant's Seal";
            relicMerchantsSeal.loreDescription = "Cuts all Shop Dust prices by 50%; +1 Fortune.";
            relicMerchantsSeal.icon = relicCoinSealSprite;
            relicMerchantsSeal.grantsShopDiscount = true;
            relicMerchantsSeal.fortuneBonus = 1f;

            var relicCapacitor = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AstralCapacitor.asset");
            relicCapacitor.itemName = "Astral Capacitor";
            relicCapacitor.loreDescription = "Doubles Active Relic charge capacity (2x Overcharge); +1 Hymn Charge.";
            relicCapacitor.icon = batterySprite;
            relicCapacitor.grantsDoubleActiveCharge = true;
            relicCapacitor.bonusCharges = 1;

            var relicScapular = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_VesselsScapular.asset");
            relicScapular.itemName = "Vessel's Scapular";
            relicScapular.loreDescription = "Once per room, dropping to <=25 Life grants +25 Soul Fire; +15 Soul Fire.";
            relicScapular.icon = relicMantleCloakSprite;
            relicScapular.grantsLowHealthSoulShield = true;
            relicScapular.soulFireOnPickup = 15f;

            var relicDreadVisage = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_DreadVisage.asset");
            relicDreadVisage.itemName = "Dread Visage";
            relicDreadVisage.loreDescription = "Chance (scales with Fortune) to inflict Fear on enemies; +1.5 Power, +1 Fortune.";
            relicDreadVisage.icon = relicSkullMaskSprite;
            relicDreadVisage.powerBonus = 1.5f;
            relicDreadVisage.fortuneBonus = 1f;
            relicDreadVisage.behaviorModules = new List<ProjectileBehaviorModule> { fearTearMod };

            var relicSerpentsTear = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SerpentsTear.asset");
            relicSerpentsTear.itemName = "Serpent's Tear";
            relicSerpentsTear.loreDescription = "Tears inflict Burn DoT & Chill slow on hit; +2 Power, +0.15 Cadence.";
            relicSerpentsTear.icon = relicPhialFlaskSprite;
            relicSerpentsTear.powerBonus = 2f;
            relicSerpentsTear.cadenceBonus = 0.15f;
            relicSerpentsTear.behaviorModules = new List<ProjectileBehaviorModule> { venomTearMod };

            var relicFirstSunsEye = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_FirstSunsEye.asset");
            relicFirstSunsEye.itemName = "First Sun's Eye";
            relicFirstSunsEye.loreDescription = "Crushing solar tears: 2.0x Power +4 Flat Power, slower Cadence (-0.3).";
            relicFirstSunsEye.icon = relicOrbEyeSprite;
            relicFirstSunsEye.powerMultiplier = 2.0f;
            relicFirstSunsEye.powerBonus = 4f;
            relicFirstSunsEye.cadenceBonus = -0.3f;

            var relicStarlightDraught = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_StarlightDraught.asset");
            relicStarlightDraught.itemName = "Starlight Draught";
            relicStarlightDraught.loreDescription = "Rapid-fire cosmos: +2.2 Cadence & +4 Velocity, 0.42x Power.";
            relicStarlightDraught.icon = relicPhialFlaskSprite;
            relicStarlightDraught.powerMultiplier = 0.42f;
            relicStarlightDraught.cadenceBonus = 2.2f;
            relicStarlightDraught.velocityBonus = 4f;

            var relicTriplePillar = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_TriplePillar.asset");
            relicTriplePillar.itemName = "Third Pillar Gaze";
            relicTriplePillar.loreDescription = "+2 Extra Projectiles (Triple Shot), slightly slower Cadence (-0.15).";
            relicTriplePillar.icon = relicPrismSprite;
            relicTriplePillar.extraProjectiles = 2;
            relicTriplePillar.cadenceBonus = -0.15f;

            var relicSunlitSickle = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SunlitSickle.asset");
            relicSunlitSickle.itemName = "Sunlit Sickle";
            relicSunlitSickle.loreDescription = "Fast orbital blade dealing 18 contact damage; +2 Power.";
            relicSunlitSickle.icon = relicBladeFangSprite;
            relicSunlitSickle.powerBonus = 2f;
            relicSunlitSickle.grantsOrbitalFamiliar = true;

            var relicMothersHeartbeat = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_MothersHeartbeat.asset");
            relicMothersHeartbeat.itemName = "Mother's Heartbeat";
            relicMothersHeartbeat.loreDescription = "+25 Max Base Life, full Life heal, and +1.5 Power.";
            relicMothersHeartbeat.icon = heartSprite;
            relicMothersHeartbeat.maxHealthBonus = 25f;
            relicMothersHeartbeat.healOnPickup = 200f;
            relicMothersHeartbeat.powerBonus = 1.5f;

            var relicPillarMarrow = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_PillarMarrow.asset");
            relicPillarMarrow.itemName = "Pillar Marrow";
            relicPillarMarrow.loreDescription = "+20 Max Base Life, +3.0 Power, and +0.15 Cadence.";
            relicPillarMarrow.icon = relicBladeFangSprite;
            relicPillarMarrow.maxHealthBonus = 20f;
            relicPillarMarrow.powerBonus = 3f;
            relicPillarMarrow.cadenceBonus = 0.15f;

            var relicAstralPhial = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AstralPhial.asset");
            relicAstralPhial.itemName = "Astral Phial";
            relicAstralPhial.loreDescription = "+20 Max Base Life, +20 Soul Fire, and +0.25 Cadence.";
            relicAstralPhial.icon = relicPhialFlaskSprite;
            relicAstralPhial.maxHealthBonus = 20f;
            relicAstralPhial.soulFireOnPickup = 20f;
            relicAstralPhial.cadenceBonus = 0.25f;

            var relicPentagramGrief = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_PentagramOfGrief.asset");
            relicPentagramGrief.itemName = "Pentagram of Grief";
            relicPentagramGrief.loreDescription = "+5.5 Power, 1.18x Power Multiplier, and +25 Void Ash.";
            relicPentagramGrief.icon = relicSkullMaskSprite;
            relicPentagramGrief.powerBonus = 5.5f;
            relicPentagramGrief.powerMultiplier = 1.18f;
            relicPentagramGrief.voidAshOnPickup = 25f;

            var relicAttractor = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_StrangeAttractor.asset");
            relicAttractor.itemName = "Attractor Lens";
            relicAttractor.loreDescription = "Tears magnetically pull enemies & drops toward them; +2 Power, +2 Reach.";
            relicAttractor.icon = relicRingHaloSprite;
            relicAttractor.powerBonus = 2f;
            relicAttractor.reachBonus = 2f;
            relicAttractor.behaviorModules = new List<ProjectileBehaviorModule> { magnetPullMod };

            var relicShatteredBundle = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_ShatteredBundle.asset");
            relicShatteredBundle.itemName = "Shattered Bundle";
            relicShatteredBundle.loreDescription = "Gain bonus Dust, +1 Astral Key & +1 Shatter Spark on pickups; +1 Fortune.";
            relicShatteredBundle.icon = relicCoinSealSprite;
            relicShatteredBundle.grantsDoublePickupYield = true;
            relicShatteredBundle.fortuneBonus = 1f;

            var relicAlchemistsHalo = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_AlchemistsHalo.asset");
            relicAlchemistsHalo.itemName = "Alchemist's Halo";
            relicAlchemistsHalo.loreDescription = "Identifies all Astral Capsules & turns Void Warps into Power Up; +1.5 Fortune.";
            relicAlchemistsHalo.icon = relicRingHaloSprite;
            relicAlchemistsHalo.grantsPositiveCapsules = true;
            relicAlchemistsHalo.fortuneBonus = 1.5f;

            var relicGodheadHalo = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_GodheadHalo.asset");
            relicGodheadHalo.itemName = "Halo of the First Sun";
            relicGodheadHalo.loreDescription = "Tears track enemies & burn everything inside a golden halo; +2.5 Power, +0.15 Cadence.";
            relicGodheadHalo.icon = relicSunCoreSprite;
            relicGodheadHalo.powerBonus = 2.5f;
            relicGodheadHalo.cadenceBonus = 0.15f;
            relicGodheadHalo.soulFireOnPickup = 25f;
            relicGodheadHalo.behaviorModules = new List<ProjectileBehaviorModule> { homingMod, godheadAuraMod };

            var relicFourPillars = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_FourPillarsHorn.asset");
            relicFourPillars.itemName = "Four Pillars Horn";
            relicFourPillars.loreDescription = "Chance (scales with Fortune) to fire 4-way cardinal tears & beams; +1.5 Power, +1 Fortune.";
            relicFourPillars.icon = relicPillarScepterSprite;
            relicFourPillars.powerBonus = 1.5f;
            relicFourPillars.fortuneBonus = 1f;
            relicFourPillars.behaviorModules = new List<ProjectileBehaviorModule> { crossVolleyMod };

            var relicEndlessLedger = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_EndlessLedger.asset");
            relicEndlessLedger.itemName = "Endless Ledger";
            relicEndlessLedger.loreDescription = "Shop pedestals immediately restock new wares after purchase; +15 Soul Fire, +1 Fortune.";
            relicEndlessLedger.icon = relicScrollTomeSprite;
            relicEndlessLedger.grantsShopRestock = true;
            relicEndlessLedger.soulFireOnPickup = 15f;
            relicEndlessLedger.fortuneBonus = 1f;

            var relicDeepCoal = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_LumpOfCoal.asset");
            relicDeepCoal.itemName = "Ember of the Deep Void";
            relicDeepCoal.loreDescription = "Tears grow bigger and deal higher damage the further they fly; +2 Reach.";
            relicDeepCoal.icon = relicSunCoreSprite;
            relicDeepCoal.reachBonus = 2f;
            relicDeepCoal.behaviorModules = new List<ProjectileBehaviorModule> { coalScalingMod };

            var relicSolarJudgment = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_SolarJudgment.asset");
            relicSolarJudgment.itemName = "Solar Judgment";
            relicSolarJudgment.loreDescription = "Chance (scales with Fortune) to call down Holy Light sky-pillars; +2.5 Power, +1 Fortune.";
            relicSolarJudgment.icon = relicPillarScepterSprite;
            relicSolarJudgment.powerBonus = 2.5f;
            relicSolarJudgment.fortuneBonus = 1f;
            relicSolarJudgment.behaviorModules = new List<ProjectileBehaviorModule> { holyLightMod };

            var relicCrackedSunCurse = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_CurseCrackedSun.asset");
            relicCrackedSunCurse.itemName = "Curse of the Cracked Sun";
            relicCrackedSunCurse.loreDescription = "At <=34% Base Life: +6 Power, 1.25x Power, +1.5 Move Speed; +25 Void Ash.";
            relicCrackedSunCurse.icon = relicSunCoreSprite;
            relicCrackedSunCurse.grantsLowHpRage = true;
            relicCrackedSunCurse.voidAshOnPickup = 25f;

            var relicTreasury = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_TreasuryOfDust.asset");
            relicTreasury.itemName = "Treasury of Dust";
            relicTreasury.loreDescription = "Grants +0.25 Power per held Cosmic Dust; +1 Fortune.";
            relicTreasury.icon = relicCoinSealSprite;
            relicTreasury.grantsDustPowerScaling = true;
            relicTreasury.fortuneBonus = 1f;

            var relicCometRam = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_CometRam.asset");
            relicCometRam.itemName = "Comet Ram";
            relicCometRam.loreDescription = "Dashing slams enemies for 2.2x Power + knockback; +0.25 Agility, +0.8 Move Speed.";
            relicCometRam.icon = relicBladeFangSprite;
            relicCometRam.grantsDashRamming = true;
            relicCometRam.agilityBonus = 0.25f;
            relicCometRam.moveSpeedBonus = 0.8f;

            var relicCrustSeeker = CreateOrReplaceAsset<EmotionItemData>(DataFolder + "/Relic_CrustSeeker.asset");
            relicCrustSeeker.itemName = "Crust Seeker";
            relicCrustSeeker.loreDescription = "Reveals all Secret Rooms on every floor; grants +3 Shatter Sparks.";
            relicCrustSeeker.icon = relicScrollTomeSprite;
            relicCrustSeeker.grantsSecretRoomSense = true;
            relicCrustSeeker.sparksOnPickup = 3;

            var allRelics = new List<EmotionItemData> { relic32, relicSoulLantern, relicSunCore, relicTwinPrism, relicLoneliness, relicPurse, relicSpoon, relicElastic, relicGuardianStar, relicSisterEmber, relicMothersHive, relicSpectralVeil, relicMantle, relicBroodCrown, relicLivingArc, relicTinyCosmos, relicBlightCloud, relicAstralGreed, relicAstralLens, relicTwinVision, relicBurstTear, relicNineLives, relicShatterFang, relicVoidVessel, relicOmniscience, relicSingularity, relicLunarReflection, relicUnbrokenCrown, relicMerchantsSeal, relicCapacitor, relicScapular, relicDreadVisage, relicSerpentsTear, relicFirstSunsEye, relicStarlightDraught, relicTriplePillar, relicSunlitSickle, relicMothersHeartbeat, relicPillarMarrow, relicAstralPhial, relicPentagramGrief, relicAttractor, relicShatteredBundle, relicAlchemistsHalo, relicGodheadHalo, relicFourPillars, relicEndlessLedger, relicDeepCoal, relicSolarJudgment, relicCrackedSunCurse, relicTreasury, relicCometRam, relicCrustSeeker };

            // God Blessings & Devotion Boons
            var blessingFirstTear = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_FirstTear.asset");
            blessingFirstTear.blessingName = "First Tear of Death";
            blessingFirstTear.patronGod = GodAspect.Death;
            blessingFirstTear.description = "+1 Charge, +2 Charged Multishot, and Star Tear Trail.";
            blessingFirstTear.bonusCharges = 1;
            blessingFirstTear.chargedMultishotBonus = 2;
            blessingFirstTear.grantedModules = new List<ProjectileBehaviorModule> { starTearMod };

            var blessingLifeBoon = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_SolarAwakening.asset");
            blessingLifeBoon.blessingName = "Solar Awakening";
            blessingLifeBoon.patronGod = GodAspect.Life;
            blessingLifeBoon.description = "+8 Power and Solar Flare explosions on hit.";
            blessingLifeBoon.flatPowerBonus = 8f;
            blessingLifeBoon.grantedModules = new List<ProjectileBehaviorModule> { solarFlareMod };

            var blessingElementsBoon = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_ChoirHarmony.asset");
            blessingElementsBoon.blessingName = "Choir Harmony";
            blessingElementsBoon.patronGod = GodAspect.Elements;
            blessingElementsBoon.description = "+1.2x Cadence and +1 Bonus Charge.";
            blessingElementsBoon.cadenceMultiplier = 1.2f;
            blessingElementsBoon.bonusCharges = 1;

            var blessingFateBoon = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_GoldenThread.asset");
            blessingFateBoon.blessingName = "Golden Thread";
            blessingFateBoon.patronGod = GodAspect.Fate;
            blessingFateBoon.description = "+4 Velocity, +3 Reach, and +5 Power.";
            blessingFateBoon.velocityBonus = 4f;
            blessingFateBoon.reachBonus = 3f;
            blessingFateBoon.flatPowerBonus = 5f;

            var blessingDreamsBoon = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_AstralDream.asset");
            blessingDreamsBoon.blessingName = "Astral Dream";
            blessingDreamsBoon.patronGod = GodAspect.Dreams;
            blessingDreamsBoon.description = "+35 Soul Fire and +0.25 Agility.";
            blessingDreamsBoon.soulFireGranted = 35f;
            blessingDreamsBoon.agilityBonus = 0.25f;

            var blessingOathOfAsh = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_OathOfAsh.asset");
            blessingOathOfAsh.blessingName = "Oath of Ash";
            blessingOathOfAsh.patronGod = GodAspect.Death;
            blessingOathOfAsh.description = "+50 Void Ash, +1 Fortune, and Fear Tear proc.";
            blessingOathOfAsh.voidAshGranted = 50f;
            blessingOathOfAsh.fortuneBonus = 1f;
            blessingOathOfAsh.grantedModules = new List<ProjectileBehaviorModule> { fearTearMod };

            var blessingConstellationCov = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_ConstellationCovenant.asset");
            blessingConstellationCov.blessingName = "Constellation Covenant";
            blessingConstellationCov.patronGod = GodAspect.Death;
            blessingConstellationCov.description = "+1 Extra Projectile, +25 Soul Fire, and Chain Arc lightning.";
            blessingConstellationCov.extraProjectiles = 1;
            blessingConstellationCov.soulFireGranted = 25f;
            blessingConstellationCov.grantedModules = new List<ProjectileBehaviorModule> { chainArcMod };

            var blessingHeartSolaris = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_HeartOfSolaris.asset");
            blessingHeartSolaris.blessingName = "Heart of Solaris";
            blessingHeartSolaris.patronGod = GodAspect.Life;
            blessingHeartSolaris.description = "+30 Max Base Life, +4 Power, and Critical Fang shots.";
            blessingHeartSolaris.maxHealthBonus = 30f;
            blessingHeartSolaris.flatPowerBonus = 4f;
            blessingHeartSolaris.grantedModules = new List<ProjectileBehaviorModule> { critToothMod };

            var blessingRagingCorona = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_RagingCorona.asset");
            blessingRagingCorona.blessingName = "Raging Corona";
            blessingRagingCorona.patronGod = GodAspect.Life;
            blessingRagingCorona.description = "1.25x Cadence, +3 Power, and point-blank Proptosis tears.";
            blessingRagingCorona.cadenceMultiplier = 1.25f;
            blessingRagingCorona.flatPowerBonus = 3f;
            blessingRagingCorona.grantedModules = new List<ProjectileBehaviorModule> { proptosisMod };

            var blessingTectonicBulwark = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_TectonicBulwark.asset");
            blessingTectonicBulwark.blessingName = "Tectonic Bulwark";
            blessingTectonicBulwark.patronGod = GodAspect.Elements;
            blessingTectonicBulwark.description = "+25 Max Base Life, +25 Soul Fire, and Piercing Bounce.";
            blessingTectonicBulwark.maxHealthBonus = 25f;
            blessingTectonicBulwark.soulFireGranted = 25f;
            blessingTectonicBulwark.grantedModules = new List<ProjectileBehaviorModule> { pierceBounceMod };

            var blessingTempestRefrain = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_TempestRefrain.asset");
            blessingTempestRefrain.blessingName = "Tempest Refrain";
            blessingTempestRefrain.patronGod = GodAspect.Elements;
            blessingTempestRefrain.description = "+1 Extra Projectile, +3 Velocity, and Venom Tear Burn/Chill.";
            blessingTempestRefrain.extraProjectiles = 1;
            blessingTempestRefrain.velocityBonus = 3f;
            blessingTempestRefrain.grantedModules = new List<ProjectileBehaviorModule> { venomTearMod };

            var blessingInevitableArc = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_InevitableArc.asset");
            blessingInevitableArc.blessingName = "Inevitable Arc";
            blessingInevitableArc.patronGod = GodAspect.Fate;
            blessingInevitableArc.description = "Homing tears, +1.5 Fortune, and +4 Reach.";
            blessingInevitableArc.fortuneBonus = 1.5f;
            blessingInevitableArc.reachBonus = 4f;
            blessingInevitableArc.grantedModules = new List<ProjectileBehaviorModule> { homingMod };

            var blessingEchoingPendulum = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_EchoingPendulum.asset");
            blessingEchoingPendulum.blessingName = "Echoing Pendulum";
            blessingEchoingPendulum.patronGod = GodAspect.Fate;
            blessingEchoingPendulum.description = "Boomerang return tears, +1 Bonus Charge, and +3.5 Power.";
            blessingEchoingPendulum.bonusCharges = 1;
            blessingEchoingPendulum.flatPowerBonus = 3.5f;
            blessingEchoingPendulum.grantedModules = new List<ProjectileBehaviorModule> { boomerangMod };

            var blessingLucidPhantasm = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_LucidPhantasm.asset");
            blessingLucidPhantasm.blessingName = "Lucid Phantasm";
            blessingLucidPhantasm.patronGod = GodAspect.Dreams;
            blessingLucidPhantasm.description = "Spectral obstacle-piercing tears, +25 Soul Fire, and +0.25 Agility.";
            blessingLucidPhantasm.soulFireGranted = 25f;
            blessingLucidPhantasm.agilityBonus = 0.25f;
            blessingLucidPhantasm.grantedModules = new List<ProjectileBehaviorModule> { spectralMod };

            var blessingNebulaChorus = CreateOrReplaceAsset<GodBlessingData>(DataFolder + "/Blessing_NebulaChorus.asset");
            blessingNebulaChorus.blessingName = "Nebula Chorus";
            blessingNebulaChorus.patronGod = GodAspect.Dreams;
            blessingNebulaChorus.description = "+25 Void Ash, +3 Power, and Cosmic Wisp swarm.";
            blessingNebulaChorus.voidAshGranted = 25f;
            blessingNebulaChorus.flatPowerBonus = 3f;
            blessingNebulaChorus.grantedModules = new List<ProjectileBehaviorModule> { wispSwarmMod };

            var allBlessings = new List<GodBlessingData>
            {
                blessingFirstTear, blessingOathOfAsh, blessingConstellationCov,
                blessingLifeBoon, blessingHeartSolaris, blessingRagingCorona,
                blessingElementsBoon, blessingTectonicBulwark, blessingTempestRefrain,
                blessingFateBoon, blessingInevitableArc, blessingEchoingPendulum,
                blessingDreamsBoon, blessingLucidPhantasm, blessingNebulaChorus
            };

            // Pixies (3)
            var pixieLumis = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_Lumis.asset");
            pixieLumis.pixieName = "Lumis";
            pixieLumis.effectDescription = "+3 Power and refunds 1 Hymn charge per room cleared.";
            pixieLumis.icon = pixieSprite;
            pixieLumis.glowColor = new Color(0.55f, 0.95f, 1f);
            pixieLumis.powerBonus = 3f;
            pixieLumis.refundChargeOnRoomClear = true;

            var pixieVesper = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_Vesper.asset");
            pixieVesper.pixieName = "Vesper";
            pixieVesper.effectDescription = "+1.5 Reach and higher enemy loot drop rates.";
            pixieVesper.icon = pixieSprite;
            pixieVesper.glowColor = new Color(0.75f, 0.55f, 1f);
            pixieVesper.reachBonus = 1.5f;
            pixieVesper.boostDropRates = true;

            var pixieEmber = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_Ember.asset");
            pixieEmber.pixieName = "Ember";
            pixieEmber.effectDescription = "+4 Power and +0.15 Cadence.";
            pixieEmber.icon = pixieSprite;
            pixieEmber.glowColor = new Color(1f, 0.55f, 0.25f);
            pixieEmber.powerBonus = 4f;
            pixieEmber.cadenceBonus = 0.15f;

            var pixieSolarHorn = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_AstralHorn.asset");
            pixieSolarHorn.pixieName = "Solar Horn";
            pixieSolarHorn.effectDescription = "+3.5 Power.";
            pixieSolarHorn.icon = pixieSprite;
            pixieSolarHorn.glowColor = new Color(1f, 0.35f, 0.35f);
            pixieSolarHorn.powerBonus = 3.5f;

            var pixieChronos = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_ChronosMote.asset");
            pixieChronos.pixieName = "Chronos Mote";
            pixieChronos.effectDescription = "+0.38 Cadence (faster casts).";
            pixieChronos.icon = pixieSprite;
            pixieChronos.glowColor = new Color(0.45f, 0.95f, 1f);
            pixieChronos.cadenceBonus = 0.38f;

            var pixieFatesSpeck = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_FatesSpeck.asset");
            pixieFatesSpeck.pixieName = "Fate's Speck";
            pixieFatesSpeck.effectDescription = "+2.0 Fortune (Luck) & higher loot drops.";
            pixieFatesSpeck.icon = pixieSprite;
            pixieFatesSpeck.glowColor = new Color(1f, 0.88f, 0.35f);
            pixieFatesSpeck.fortuneBonus = 2.0f;
            pixieFatesSpeck.boostDropRates = true;

            var pixieCometTail = CreateOrReplaceAsset<PixieData>(DataFolder + "/Pixie_CometTail.asset");
            pixieCometTail.pixieName = "Comet Tail";
            pixieCometTail.effectDescription = "+3.0 Reach and +1.0 Move Speed.";
            pixieCometTail.icon = pixieSprite;
            pixieCometTail.glowColor = new Color(0.65f, 1f, 0.72f);
            pixieCometTail.reachBonus = 3.0f;
            pixieCometTail.moveSpeedBonus = 1.0f;

            var allPixies = new List<PixieData> { pixieLumis, pixieVesper, pixieEmber, pixieSolarHorn, pixieChronos, pixieFatesSpeck, pixieCometTail };

            // Echo Consumables
            var echo32 = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_32ndCut.asset");
            echo32.echoName = "Echo of the 32nd Cut";
            echo32.loreEffectText = "Splits every active projectile in the room.";
            echo32.icon = echoRunestoneSprite;
            echo32.effectType = EchoEffectType.EchoOfThe32ndCut;

            var echoSoulFire = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_SoulFire.asset");
            echoSoulFire.echoName = "Echo of Soul Fire";
            echoSoulFire.loreEffectText = "Grants +25 Soul Fire shield health.";
            echoSoulFire.icon = soulFireSprite;
            echoSoulFire.effectType = EchoEffectType.EchoOfSoulFire;
            echoSoulFire.numericValue = 25f;

            var echoFirstTear = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_FirstTear.asset");
            echoFirstTear.echoName = "Echo of the First Tear";
            echoFirstTear.loreEffectText = "Spawns a protective constellation ring of 5 Star Nodes.";
            echoFirstTear.icon = starNodeSprite;
            echoFirstTear.effectType = EchoEffectType.EchoOfFirstTear;
            echoFirstTear.numericValue = 5f;

            var echoReverence = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_Reverence.asset");
            echoReverence.echoName = "Echo of Reverence";
            echoReverence.loreEffectText = "Instantly refills all Hymn charges.";
            echoReverence.icon = batterySprite;
            echoReverence.effectType = EchoEffectType.EchoOfReverence;

            var echoPerthro = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_Perthro.asset");
            echoPerthro.echoName = "Echo of the Fracture";
            echoPerthro.loreEffectText = "Rerolls unclaimed Relic and Shop pedestals in the room.";
            echoPerthro.icon = diceAltarSprite;
            echoPerthro.effectType = EchoEffectType.EchoOfPerthro;

            var echoSun = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_TheSun.asset");
            echoSun.echoName = "Echo of the Sun";
            echoSun.loreEffectText = "Restores full Life, reveals every room, and scorches nearby foes.";
            echoSun.icon = relicSunCoreSprite;
            echoSun.effectType = EchoEffectType.EchoOfTheSun;
            echoSun.numericValue = 55f;

            var echoHermit = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_TheHermit.asset");
            echoHermit.echoName = "Echo of the Hermit";
            echoHermit.loreEffectText = "Teleports directly to the Cosmic Shop.";
            echoHermit.icon = echoRunestoneSprite;
            echoHermit.effectType = EchoEffectType.EchoOfTheHermit;

            var echoDoubleDust = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_Abundance.asset");
            echoDoubleDust.echoName = "Echo of Abundance";
            echoDoubleDust.loreEffectText = "Doubles your Cosmic Dust (+10 min) and grants +1 Astral Key.";
            echoDoubleDust.icon = relicCoinSealSprite;
            echoDoubleDust.effectType = EchoEffectType.EchoOfDoubleDust;

            var echoJoker = CreateOrReplaceAsset<EchoConsumableData>(DataFolder + "/Echo_TheJoker.asset");
            echoJoker.echoName = "Echo of the Sanctuary";
            echoJoker.loreEffectText = "Teleports directly to the Prayer Sanctuary.";
            echoJoker.icon = echoRunestoneSprite;
            echoJoker.effectType = EchoEffectType.EchoOfTheJoker;

            var allEchoes = new List<EchoConsumableData> { echo32, echoSoulFire, echoFirstTear, echoReverence, echoPerthro, echoSun, echoHermit, echoDoubleDust, echoJoker };

            // Active Relics
            var activePillar = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_5thPillar.asset");
            activePillar.relicName = "The 5th Pillar";
            activePillar.description = "Fires a piercing beam along your aim direction.";
            activePillar.icon = relicPillarScepterSprite;
            activePillar.chargeMode = ActiveChargeMode.RoomClears;
            activePillar.maxChargeRequirement = 2f;
            activePillar.effectType = ActiveRelicEffect.The5thPillarBeam;
            activePillar.effectPower = 55f;

            var activeSymphony = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_Symphony.asset");
            activeSymphony.relicName = "Symphony of Destruction";
            activeSymphony.description = "Blasts all enemies in the room with elemental force.";
            activeSymphony.icon = relicSunCoreSprite;
            activeSymphony.chargeMode = ActiveChargeMode.RoomClears;
            activeSymphony.maxChargeRequirement = 3f;
            activeSymphony.effectType = ActiveRelicEffect.SymphonyOfDestruction;
            activeSymphony.effectPower = 70f;
            activeSymphony.effectRadius = 7f;

            var activeEmbrace = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_MothersEmbrace.asset");
            activeEmbrace.relicName = "Mother's Embrace";
            activeEmbrace.description = "Restores 40 Life and grants 2s invulnerability.";
            activeEmbrace.icon = heartSprite;
            activeEmbrace.chargeMode = ActiveChargeMode.RoomClears;
            activeEmbrace.maxChargeRequirement = 4f;
            activeEmbrace.effectType = ActiveRelicEffect.MothersEmbraceHeal;
            activeEmbrace.effectPower = 40f;

            var activeCosmicDie = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_CosmicDie.asset");
            activeCosmicDie.relicName = "Die of the Mother";
            activeCosmicDie.description = "Rerolls unclaimed Relic pedestals and Shop wares in the room.";
            activeCosmicDie.icon = diceAltarSprite;
            activeCosmicDie.chargeMode = ActiveChargeMode.RoomClears;
            activeCosmicDie.maxChargeRequirement = 4f;
            activeCosmicDie.effectType = ActiveRelicEffect.EternalDiceReroll;

            var activeHeraldsBell = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_HeraldsBell.asset");
            activeHeraldsBell.relicName = "Bell of the First Tear";
            activeHeraldsBell.description = "Conjures 3 homing Cosmic Wisps (5 if Empowered).";
            activeHeraldsBell.icon = relicRingHaloSprite;
            activeHeraldsBell.chargeMode = ActiveChargeMode.RoomClears;
            activeHeraldsBell.maxChargeRequirement = 2f;
            activeHeraldsBell.effectType = ActiveRelicEffect.SwarmConjure;
            activeHeraldsBell.effectPower = 3f;

            var activeVoidGrimoire = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_VoidGrimoire.asset");
            activeVoidGrimoire.relicName = "Void Grimoire";
            activeVoidGrimoire.description = "Unleashes a devastating room-wide obsidian burst across all enemies.";
            activeVoidGrimoire.icon = relicScrollTomeSprite;
            activeVoidGrimoire.chargeMode = ActiveChargeMode.RoomClears;
            activeVoidGrimoire.maxChargeRequirement = 4f;
            activeVoidGrimoire.effectType = ActiveRelicEffect.VoidGrimoire;
            activeVoidGrimoire.effectPower = 55f;
            activeVoidGrimoire.effectRadius = 8f;

            var activeSoulConverter = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_SoulConverter.asset");
            activeSoulConverter.relicName = "Soul Converter";
            activeSoulConverter.description = "Transmutes 25 Soul Fire into +15 permanent Max Base Life.";
            activeSoulConverter.icon = soulFireSprite;
            activeSoulConverter.chargeMode = ActiveChargeMode.SecondsCooldown;
            activeSoulConverter.maxChargeRequirement = 1f;
            activeSoulConverter.effectType = ActiveRelicEffect.SoulConverter;

            var activeFractureDie = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_FractureDie.asset");
            activeFractureDie.relicName = "The D20 Shard";
            activeFractureDie.description = "Rerolls loose pickups in the room into random drops and chests.";
            activeFractureDie.icon = relicPrismSprite;
            activeFractureDie.chargeMode = ActiveChargeMode.RoomClears;
            activeFractureDie.maxChargeRequirement = 4f;
            activeFractureDie.effectType = ActiveRelicEffect.CosmicD20PickupReroll;

            var activeAstralAegis = CreateOrReplaceAsset<ActiveRelicData>(DataFolder + "/ActiveRelic_AstralAegis.asset");
            activeAstralAegis.relicName = "Veil of the First Night";
            activeAstralAegis.description = "Grants 5.5s invulnerability and a blazing contact aura.";
            activeAstralAegis.icon = relicMantleCloakSprite;
            activeAstralAegis.chargeMode = ActiveChargeMode.RoomClears;
            activeAstralAegis.maxChargeRequirement = 3f;
            activeAstralAegis.effectType = ActiveRelicEffect.AstralAegisShield;
            activeAstralAegis.effectPower = 18f;
            activeAstralAegis.effectRadius = 5.5f;

            var allActiveRelics = new List<ActiveRelicData> { activePillar, activeSymphony, activeEmbrace, activeCosmicDie, activeHeraldsBell, activeVoidGrimoire, activeSoulConverter, activeFractureDie, activeAstralAegis };

            // 5 Playable Sibling Characters
            var charDeath = CreateSiblingAsset("Sibling_Death", "Death", GodAspect.Death, "The First Tear — weaves starlight constellations.", playerSprite, Color.white, 100f, 25f, 24f, 1f, 16f, 10f, 7.5f, 1f, 0, fallbackHymn, weepingHymn, relic32, pixieLumis, activePillar, echo32);
            var charLife = CreateSiblingAsset("Sibling_Life", "Life", GodAspect.Life, "Cracking Rage — high power and solar flares.", playerLifeSprite, Color.white, 120f, 0f, 30f, 1.05f, 16f, 9.5f, 7.8f, 1.05f, 0, fallbackHymn, solarHymn, relicSunCore, pixieEmber, activeSymphony, echoSoulFire);
            var charElements = CreateSiblingAsset("Sibling_Elements", "Elements", GodAspect.Elements, "Symphony of Reverence — rapid cadence & extra charges.", playerElementsSprite, Color.white, 90f, 25f, 22f, 1.25f, 16f, 10.5f, 7.6f, 1f, 1, fallbackHymn, choirHymn, relicSoulLantern, pixieLumis, activeSymphony, echoReverence);
            var charFate = CreateSiblingAsset("Sibling_Fate", "Fate", GodAspect.Fate, "Golden Thread — piercing velocity & Die of the Mother.", playerFateSprite, Color.white, 80f, 50f, 26f, 1.1f, 21f, 13.5f, 7.8f, 1.1f, 0, fallbackHymn, threadHymn, relicTwinPrism, pixieVesper, activeCosmicDie, echoPerthro);
            var charDreams = CreateSiblingAsset("Sibling_Dreams", "Dreams", GodAspect.Dreams, "Astral Mirage — fragile vessel with high agility.", playerDreamsSprite, Color.white, 75f, 50f, 21f, 1.15f, 17f, 11f, 8.4f, 1.35f, 0, fallbackHymn, mirageHymn, relicPurse, pixieVesper, activePillar, echoFirstTear);
            var allCharacters = new List<SiblingCharacterData> { charDeath, charLife, charElements, charFate, charDreams };

            // 3. Build Prefabs
            GameObject starNodePrefab = BuildStarNodePrefab(starNodeSprite, beamMat);
            starTearMod.starNodePrefab = starNodePrefab;
            EditorUtility.SetDirty(starTearMod);
            echoFirstTear.spawnPrefab = starNodePrefab;
            EditorUtility.SetDirty(echoFirstTear);

            GameObject orbitalFamiliarPrefab = BuildOrbitalFamiliarPrefab("OrbitalFamiliar_StarShield", starNodeSprite, new Color(0.68f, 0.96f, 1f), true, 6f, 180f, 0.45f);
            relicGuardianStar.orbitalFamiliarPrefab = orbitalFamiliarPrefab;
            EditorUtility.SetDirty(relicGuardianStar);

            GameObject sunlitSicklePrefab = BuildOrbitalFamiliarPrefab("OrbitalFamiliar_SunlitSickle", sunlitSickleSprite, Color.white, false, 18f, 275f, 0.25f);
            relicSunlitSickle.orbitalFamiliarPrefab = sunlitSicklePrefab;
            EditorUtility.SetDirty(relicSunlitSickle);

            GameObject wispMinionPrefab = BuildWispMinionPrefab(pixieSprite);
            wispSwarmMod.wispMinionPrefab = wispMinionPrefab;
            relicBroodCrown.bonusWispPrefab = wispMinionPrefab;
            activeHeraldsBell.summonPrefab = wispMinionPrefab;
            EditorUtility.SetDirty(wispSwarmMod);
            EditorUtility.SetDirty(relicBroodCrown);
            EditorUtility.SetDirty(activeHeraldsBell);

            GameObject blightCloudPrefab = BuildBlightCloudPrefab(blightCloudSprite);
            blightCloudMod.blightCloudPrefab = blightCloudPrefab;
            EditorUtility.SetDirty(blightCloudMod);

            GameObject playerProjPrefab = BuildPlayerProjectilePrefab(tearSprite, starNodePrefab);
            GameObject explosiveOrbPrefab = BuildExplosiveOrbPrefab(sparkSprite);
            GameObject enemyProjPrefab = BuildEnemyProjectilePrefab(emberSprite);
            GameObject shootingFamiliarPrefab = BuildShootingFamiliarPrefab(pixieSprite, playerProjPrefab);
            relicSisterEmber.shootingFamiliarPrefab = shootingFamiliarPrefab;
            EditorUtility.SetDirty(relicSisterEmber);
            fallbackHymn.projectilePrefab = playerProjPrefab;
            weepingHymn.projectilePrefab = playerProjPrefab;
            weepingUpgraded.projectilePrefab = playerProjPrefab;
            solarHymn.projectilePrefab = playerProjPrefab;
            choirHymn.projectilePrefab = playerProjPrefab;
            threadHymn.projectilePrefab = playerProjPrefab;
            mirageHymn.projectilePrefab = playerProjPrefab;
            pillarSurgeHymn.projectilePrefab = playerProjPrefab;
            sunbeamHymn.projectilePrefab = playerProjPrefab;
            shatterBombHymn.projectilePrefab = explosiveOrbPrefab;
            abyssalRayHymn.projectilePrefab = playerProjPrefab;
            tectonicPulseHymn.projectilePrefab = playerProjPrefab;
            EditorUtility.SetDirty(fallbackHymn);
            EditorUtility.SetDirty(weepingHymn);
            EditorUtility.SetDirty(weepingUpgraded);
            EditorUtility.SetDirty(solarHymn);
            EditorUtility.SetDirty(choirHymn);
            EditorUtility.SetDirty(threadHymn);
            EditorUtility.SetDirty(mirageHymn);
            EditorUtility.SetDirty(pillarSurgeHymn);
            EditorUtility.SetDirty(sunbeamHymn);
            EditorUtility.SetDirty(shatterBombHymn);
            EditorUtility.SetDirty(abyssalRayHymn);
            EditorUtility.SetDirty(tectonicPulseHymn);

            for (int i = 0; i < upgradeableHymns.Count; i++)
            {
                HymnAttackData baseH = upgradeableHymns[i];
                if (baseH != null && baseH.upgradedVersion != null)
                {
                    baseH.upgradedVersion.projectilePrefab = baseH.projectilePrefab;
                    EditorUtility.SetDirty(baseH.upgradedVersion);
                }
            }

            GameObject pixieOrbPrefab = BuildSimpleSpritePrefab("Pixie_OrbVisual", pixieSprite, 1200);
            GameObject dustPickupPrefab = BuildCurrencyPickupPrefab("Pickup_Dust", dustSprite, CurrencyWorldPickup2D.CurrencyKind.CosmicDust, 4);
            dustOnHitMod.dustPickupPrefab = dustPickupPrefab;
            EditorUtility.SetDirty(dustOnHitMod);
            GameObject keyPickupPrefab = BuildCurrencyPickupPrefab("Pickup_Key", keySprite, CurrencyWorldPickup2D.CurrencyKind.AstralKey, 1);
            GameObject sparkPickupPrefab = BuildCurrencyPickupPrefab("Pickup_Spark", sparkSprite, CurrencyWorldPickup2D.CurrencyKind.ShatterSpark, 1);
            GameObject goldenKeyPickupPrefab = BuildCurrencyPickupPrefab("Pickup_GoldenKey", keySprite, CurrencyWorldPickup2D.CurrencyKind.GoldenKey, 1, new Color(1f, 0.88f, 0.22f, 1f));
            GameObject goldenSparkPickupPrefab = BuildCurrencyPickupPrefab("Pickup_GoldenSpark", sparkSprite, CurrencyWorldPickup2D.CurrencyKind.GoldenSpark, 1, new Color(1f, 0.85f, 0.25f, 1f));
            GameObject heartPickupPrefab = BuildHealthPickupPrefab("Pickup_Heart", heartSprite, 20f);
            GameObject soulFirePickupPrefab = BuildSoulFirePickupPrefab("Pickup_SoulFire", soulFireSprite, 25f);
            GameObject voidAshPickupPrefab = BuildVoidAshPickupPrefab("Pickup_VoidAsh", voidAshSprite, 25f);
            GameObject batteryPickupPrefab = BuildBatteryPickupPrefab("Pickup_StarlightCell", batterySprite, 2f, false);
            GameObject echoWorldPrefab = BuildEchoPickupPrefab("Pickup_EchoWorld", echoRunestoneSprite, echo32);
            GameObject capsuleWorldPrefab = BuildCapsulePickupPrefab("Pickup_CapsuleWorld", capsuleSprite);
            GameObject pixieWorldPrefab = BuildPixiePickupPrefab("Pickup_PixieWorld", pixieSprite, pixieLumis);
            GameObject activeRelicWorldPrefab = BuildActiveRelicPickupPrefab("Pickup_ActiveRelic", relicPillarScepterSprite, activePillar);
            activePillar.worldPickupPrefab = activeRelicWorldPrefab;
            activeSymphony.worldPickupPrefab = activeRelicWorldPrefab;
            activeEmbrace.worldPickupPrefab = activeRelicWorldPrefab;
            activeCosmicDie.worldPickupPrefab = activeRelicWorldPrefab;
            activeHeraldsBell.worldPickupPrefab = activeRelicWorldPrefab;
            activeVoidGrimoire.worldPickupPrefab = activeRelicWorldPrefab;
            activeSoulConverter.worldPickupPrefab = activeRelicWorldPrefab;
            activeFractureDie.worldPickupPrefab = activeRelicWorldPrefab;
            activeAstralAegis.worldPickupPrefab = activeRelicWorldPrefab;
            EditorUtility.SetDirty(activePillar);
            EditorUtility.SetDirty(activeSymphony);
            EditorUtility.SetDirty(activeEmbrace);
            EditorUtility.SetDirty(activeCosmicDie);
            EditorUtility.SetDirty(activeHeraldsBell);
            EditorUtility.SetDirty(activeVoidGrimoire);
            EditorUtility.SetDirty(activeSoulConverter);
            EditorUtility.SetDirty(activeFractureDie);
            EditorUtility.SetDirty(activeAstralAegis);
            pixieLumis.worldPickupPrefab = pixieWorldPrefab;
            pixieVesper.worldPickupPrefab = pixieWorldPrefab;
            pixieEmber.worldPickupPrefab = pixieWorldPrefab;
            pixieSolarHorn.worldPickupPrefab = pixieWorldPrefab;
            pixieChronos.worldPickupPrefab = pixieWorldPrefab;
            pixieFatesSpeck.worldPickupPrefab = pixieWorldPrefab;
            pixieCometTail.worldPickupPrefab = pixieWorldPrefab;
            EditorUtility.SetDirty(pixieLumis);
            EditorUtility.SetDirty(pixieVesper);
            EditorUtility.SetDirty(pixieEmber);
            EditorUtility.SetDirty(pixieSolarHorn);
            EditorUtility.SetDirty(pixieChronos);
            EditorUtility.SetDirty(pixieFatesSpeck);
            EditorUtility.SetDirty(pixieCometTail);

            GameObject bombPrefab = BuildShatterSparkBombPrefab(sparkSprite);
            GameObject rockPrefab = BuildBreakableRockPrefab("Rock_Breakable", rockSprite, Color.white, false, heartPickupPrefab, null, null);
            GameObject tintedRockPrefab = BuildBreakableRockPrefab("Rock_Tinted", tintedRockSprite, Color.white, true, null, soulFirePickupPrefab, keyPickupPrefab);
            GameObject crystalPrefab = BuildBreakablePotPrefab("Crystal_Breakable", crystalPotSprite, dustPickupPrefab);
            GameObject astralDecoyPrefab = BuildAstralDecoyPrefab(playerSprite);

            GameObject relicPedestalPrefab = BuildRelicPedestalPrefab(relicSprite, allRelics, false);
            GameObject lockedRelicPedestalPrefab = BuildRelicPedestalPrefab(relicSprite, allRelics, true);
            GameObject portalPrefab = BuildPortalPrefab(portalSprite);
            GameObject crawlspacePrefab = BuildCrawlspacePrefab(crawlspaceSprite, relicPedestalPrefab, new List<GameObject> { voidAshPickupPrefab, soulFirePickupPrefab, sparkPickupPrefab, capsuleWorldPrefab });
            if (rockPrefab.TryGetComponent(out BreakableRock2D rockComp))
            {
                rockComp.crawlspacePrefab = crawlspacePrefab;
                EditorUtility.SetDirty(rockPrefab);
                PrefabUtility.SavePrefabAsset(rockPrefab);
            }

            var chestDrops = new List<GameObject> { dustPickupPrefab, heartPickupPrefab, soulFirePickupPrefab, voidAshPickupPrefab, batteryPickupPrefab, keyPickupPrefab, sparkPickupPrefab, goldenKeyPickupPrefab, goldenSparkPickupPrefab, echoWorldPrefab, capsuleWorldPrefab };
            GameObject goldenChestPrefab = BuildCosmicChestPrefab("Chest_Golden", chestSprite, Color.white, true, false, chestDrops, relicPedestalPrefab);
            GameObject freeChestPrefab = BuildCosmicChestPrefab("Chest_Cosmic", chestCosmicSprite, Color.white, false, false, chestDrops, null);
            GameObject spikedChestPrefab = BuildCosmicChestPrefab("Chest_SpikedMimic", chestSpikedSprite, Color.white, false, true, chestDrops, relicPedestalPrefab);
            activeFractureDie.d20PickupPool = new List<GameObject>(chestDrops) { goldenChestPrefab, freeChestPrefab };
            EditorUtility.SetDirty(activeFractureDie);

            GameObject roomRewardPrefab = BuildRoomRewardDropperPrefab(
                dustPickupPrefab,
                heartPickupPrefab,
                soulFirePickupPrefab,
                keyPickupPrefab,
                sparkPickupPrefab,
                goldenChestPrefab,
                freeChestPrefab,
                echoWorldPrefab,
                allEchoes,
                pixieWorldPrefab,
                allPixies,
                voidAshPickupPrefab
            );

            // Scene HUD / Draft Chest references will be wired on the scene & chest prefab
            var allDraftHymns = new List<HymnAttackData> { weepingHymn, solarHymn, choirHymn, threadHymn, mirageHymn, pillarSurgeHymn, sunbeamHymn, shatterBombHymn, abyssalRayHymn, tectonicPulseHymn };
            GameObject draftChestPrefab = BuildDraftChestPrefab(chestSprite, allDraftHymns);
            GameObject godShrineDealPrefab = BuildGodShrineDealPrefab(godPactAltarSprite, allBlessings);

            GameObject voidChaserPrefab = BuildEnemyPrefab("Enemy_VoidChaser", chaserSprite, CosmicEnemyAI2D.EnemyArchetype.VoidChaser, false, 65f, enemyProjPrefab, null, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, null, capsuleWorldPrefab);
            GameObject crimsonChestPrefab = BuildCrimsonChestPrefab(chestCrimsonSprite, chestDrops, relicPedestalPrefab, voidAshPickupPrefab, soulFirePickupPrefab, voidChaserPrefab);
            activeFractureDie.d20PickupPool.Add(crimsonChestPrefab);
            EditorUtility.SetDirty(activeFractureDie);
            if (roomRewardPrefab.TryGetComponent(out RoomRewardDropper2D rewardDropComp))
            {
                rewardDropComp.rewardEntries.Add(new RoomRewardDropper2D.WeightedPrefabEntry { label = "Crimson Chest", prefab = crimsonChestPrefab, weight = 0.35f });
                rewardDropComp.rewardEntries.Add(new RoomRewardDropper2D.WeightedPrefabEntry { label = "Starlight Cell", prefab = batteryPickupPrefab, weight = 0.55f });
                rewardDropComp.rewardEntries.Add(new RoomRewardDropper2D.WeightedPrefabEntry { label = "Golden Key", prefab = goldenKeyPickupPrefab, weight = 0.2f });
                rewardDropComp.rewardEntries.Add(new RoomRewardDropper2D.WeightedPrefabEntry { label = "Golden Spark", prefab = goldenSparkPickupPrefab, weight = 0.2f });
                EditorUtility.SetDirty(roomRewardPrefab);
                PrefabUtility.SavePrefabAsset(roomRewardPrefab);
            }
            GameObject orbitalCasterPrefab = BuildEnemyPrefab("Enemy_OrbitalCaster", casterSprite, CosmicEnemyAI2D.EnemyArchetype.OrbitalCaster, false, 55f, enemyProjPrefab, null, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, null, capsuleWorldPrefab);
            GameObject radialPulsarPrefab = BuildEnemyPrefab("Enemy_RadialPulsar", pulsarSprite, CosmicEnemyAI2D.EnemyArchetype.RadialPulsar, false, 70f, enemyProjPrefab, null, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, null, capsuleWorldPrefab);
            GameObject solarBomberPrefab = BuildEnemyPrefab("Enemy_SolarBomber", bomberSprite, CosmicEnemyAI2D.EnemyArchetype.SolarBomber, false, 48f, enemyProjPrefab, null, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, Color.white, capsuleWorldPrefab);
            GameObject phaseWeaverPrefab = BuildEnemyPrefab("Enemy_PhaseWeaver", weaverSprite, CosmicEnemyAI2D.EnemyArchetype.PhaseWeaver, false, 58f, enemyProjPrefab, null, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, Color.white, capsuleWorldPrefab);
            GameObject splitterPrefab = BuildSplitterEnemyPrefab("Enemy_FracturedSplitter", chaserSprite, voidChaserPrefab, enemyProjPrefab, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab);
            GameObject minibossPrefab = BuildEnemyPrefab("Miniboss_Echo", minibossEchoSprite, CosmicEnemyAI2D.EnemyArchetype.OrbitalCaster, true, 190f, enemyProjPrefab, draftChestPrefab, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab);
            GameObject minibossSolarPrefab = BuildEnemyPrefab("Miniboss_SolarHeretic", bomberSprite, CosmicEnemyAI2D.EnemyArchetype.RadialPulsar, true, 225f, enemyProjPrefab, draftChestPrefab, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, new Color(1f, 0.85f, 0.65f));
            GameObject minibossWraithPrefab = BuildEnemyPrefab("Miniboss_FracturedWraith", weaverSprite, CosmicEnemyAI2D.EnemyArchetype.VoidChaser, true, 200f, enemyProjPrefab, draftChestPrefab, dustPickupPrefab, keyPickupPrefab, sparkPickupPrefab, soulFirePickupPrefab, heartPickupPrefab, new Color(0.92f, 0.82f, 1f));

            GameObject bossRushAltarPrefab = BuildBossRushAltarPrefab(
                bossRushAltarSprite,
                new List<GameObject> { minibossPrefab, minibossSolarPrefab, minibossWraithPrefab },
                relicPedestalPrefab,
                voidAshPickupPrefab
            );

            // 5 God-Themed Floor Bosses
            GameObject bossSolarisPrefab = BuildBossSolarisPrefab(bossSprite, enemyProjPrefab, draftChestPrefab, relicPedestalPrefab, portalPrefab, godShrineDealPrefab, bossRushAltarPrefab, starNodePrefab);
            GameObject bossDeathPrefab = BuildGodAspectBossPrefab("Boss_FracturedEcho", "THE FRACTURED ECHO", GodAspect.Death, bossDeathSprite, Color.white, enemyProjPrefab, voidChaserPrefab, draftChestPrefab, relicPedestalPrefab, portalPrefab, godShrineDealPrefab, bossRushAltarPrefab);
            GameObject bossElementsPrefab = BuildGodAspectBossPrefab("Boss_UnformedChoir", "THE UNFORMED CHOIR", GodAspect.Elements, bossElementsSprite, Color.white, enemyProjPrefab, solarBomberPrefab, draftChestPrefab, relicPedestalPrefab, portalPrefab, godShrineDealPrefab, bossRushAltarPrefab);
            GameObject bossFatePrefab = BuildGodAspectBossPrefab("Boss_FateWeaver", "THE WEAVER OF THREADS", GodAspect.Fate, bossFateSprite, Color.white, enemyProjPrefab, phaseWeaverPrefab, draftChestPrefab, relicPedestalPrefab, portalPrefab, godShrineDealPrefab, bossRushAltarPrefab);
            GameObject bossDreamsPrefab = BuildGodAspectBossPrefab("Boss_MirrorOfLonging", "THE MIRROR OF LONGING", GodAspect.Dreams, bossDreamsSprite, Color.white, enemyProjPrefab, orbitalCasterPrefab, draftChestPrefab, relicPedestalPrefab, portalPrefab, godShrineDealPrefab, bossRushAltarPrefab);

            GameObject lightBridgePrefab = BuildLightBridgePrefab(bridgeSprite);
            GameObject prayerAltarPrefab = BuildPrayerAltarPrefab(altarSprite, allBlessings);
            GameObject bloodBankPrefab = BuildBloodBankPrefab(bloodBankSprite, relicPedestalPrefab, allRelics);
            GameObject dustBeggarPrefab = BuildDustBeggarPrefab(beggarDustSprite, chestDrops, relicPedestalPrefab, allRelics);
            GameObject keyBeggarPrefab = BuildKeyBeggarPrefab(beggarKeySprite, new List<GameObject> { goldenChestPrefab, freeChestPrefab, soulFirePickupPrefab, capsuleWorldPrefab }, relicPedestalPrefab, allRelics);
            GameObject bloodBeggarPrefab = BuildBloodBeggarPrefab(beggarBloodSprite, new List<GameObject> { soulFirePickupPrefab, voidAshPickupPrefab, capsuleWorldPrefab, keyPickupPrefab }, relicPedestalPrefab, allRelics);
            GameObject fortuneAltarPrefab = BuildFortuneAltarPrefab(fortuneOracleSprite, chestDrops, pixieWorldPrefab, allPixies);
            GameObject soulBrazierPrefab = BuildSoulBrazierPrefab(soulBrazierSprite);
            GameObject prayerStatuePrefab = BuildPrayerStatueBossPrefab(angelStatueSprite, minibossWraithPrefab, relicPedestalPrefab, keyPickupPrefab, soulFirePickupPrefab);
            GameObject slotMachinePrefab = BuildSlotMachinePrefab(slotSprite, dustPickupPrefab, heartPickupPrefab, soulFirePickupPrefab, keyPickupPrefab, sparkPickupPrefab, capsuleWorldPrefab, relicPedestalPrefab, wispMinionPrefab, voidChaserPrefab);
            GameObject sacrificePadPrefab = BuildSacrificePadPrefab(sacrificePadSprite, dustPickupPrefab, sparkPickupPrefab, goldenChestPrefab, relicPedestalPrefab);
            GameObject lavaPrefab = BuildLavaHazardPrefab(lavaSprite);
            GameObject spikesPrefab = BuildFloorSpikesPrefab(spikesSprite);
            GameObject volatileCorePrefab = BuildVolatileCorePrefab(volatileCoreSprite);
            GameObject grimaceTurretPrefab = BuildGrimaceTurretPrefab(grimaceTurretSprite, enemyProjPrefab);
            GameObject challengeShrinePrefab = BuildChallengeShrinePrefab(challengeAltarSprite, new List<GameObject> { voidChaserPrefab, orbitalCasterPrefab, radialPulsarPrefab, solarBomberPrefab, phaseWeaverPrefab }, goldenChestPrefab);
            GameObject astralDiceAltarPrefab = BuildAstralDiceAltarPrefab(diceAltarSprite, allRelics, allActiveRelics, new List<GameObject>(chestDrops) { goldenChestPrefab, freeChestPrefab });

            GameObject startIsland = BuildIslandPrefab("Island_Start", islandSprite, barrierSprite, rockSprite, RoomType.Start, null, null, null, null, root =>
            {
                var guide = CreateWorldLabel(root.transform, "StartFloorControls", new Vector3(0f, -1.65f, 0f), 1.65f, new Color(0.75f, 0.85f, 1f, 0.72f));
                guide.sortingOrder = -450;
                guide.text = "WASD: Move   |   Arrows or Mouse: Shoot   |   Space: Dash\nQ/E (L1/R1): Cycle Hymns (Hold: First/Last)   |   G: Bomb   |   R: Active   |   Tab: Echo/Capsule   |   F1: Field Guide   |   Esc: Pause";
            });
            GameObject stdCross = BuildStandardVariant("Island_Standard_CrossRocks", islandSprite, barrierSprite, rockSprite, new[] { voidChaserPrefab, orbitalCasterPrefab, solarBomberPrefab }, lavaPrefab, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, false, false, root =>
            {
                GameObject v1 = Object.Instantiate(volatileCorePrefab, root.transform);
                v1.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                GameObject v2 = Object.Instantiate(volatileCorePrefab, root.transform);
                v2.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            });
            GameObject stdLava = BuildStandardVariant("Island_Standard_LavaCorridor", islandSprite, barrierSprite, rockSprite, new[] { orbitalCasterPrefab, radialPulsarPrefab, phaseWeaverPrefab }, lavaPrefab, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, true, false, root =>
            {
                GameObject s1 = Object.Instantiate(spikesPrefab, root.transform);
                s1.transform.localPosition = new Vector3(-2.3f, -1.1f, 0f);
                GameObject s2 = Object.Instantiate(spikesPrefab, root.transform);
                s2.transform.localPosition = new Vector3(2.3f, 1.1f, 0f);
                GameObject t1 = Object.Instantiate(grimaceTurretPrefab, root.transform);
                t1.transform.localPosition = new Vector3(-2.85f, 1.95f, 0f);
                GameObject t2 = Object.Instantiate(grimaceTurretPrefab, root.transform);
                t2.transform.localPosition = new Vector3(2.85f, -1.95f, 0f);
            });
            GameObject stdSplit = BuildStandardVariant("Island_Standard_SplitEcho", islandSprite, barrierSprite, rockSprite, new[] { splitterPrefab, voidChaserPrefab }, null, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, false, true, root =>
            {
                GameObject v1 = Object.Instantiate(volatileCorePrefab, root.transform);
                v1.transform.localPosition = new Vector3(2.15f, -1.25f, 0f);
            });
            GameObject stdSwarm = BuildStandardVariant("Island_Standard_ChaserSwarm", islandSprite, barrierSprite, rockSprite, new[] { voidChaserPrefab, radialPulsarPrefab, solarBomberPrefab }, lavaPrefab, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, false, false, root =>
            {
                GameObject s1 = Object.Instantiate(spikesPrefab, root.transform);
                s1.transform.localPosition = new Vector3(0f, 1.4f, 0f);
                GameObject s2 = Object.Instantiate(spikesPrefab, root.transform);
                s2.transform.localPosition = new Vector3(0f, -1.4f, 0f);
            });
            GameObject stdBloodAltar = BuildStandardVariant("Island_Standard_BloodAltar", islandSprite, barrierSprite, rockSprite, new[] { voidChaserPrefab, phaseWeaverPrefab }, null, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, false, false, root =>
            {
                GameObject bank = Object.Instantiate(bloodBankPrefab, root.transform);
                bank.transform.localPosition = new Vector3(-2.1f, 0.15f, 0f);
                GameObject keyBeggar = Object.Instantiate(keyBeggarPrefab, root.transform);
                keyBeggar.transform.localPosition = new Vector3(2.1f, 0.15f, 0f);
                GameObject bloodBeggar = Object.Instantiate(bloodBeggarPrefab, root.transform);
                bloodBeggar.transform.localPosition = new Vector3(0f, -1.65f, 0f);
            });
            GameObject stdRemnant = BuildStandardVariant("Island_Standard_RemnantShrine", islandSprite, barrierSprite, rockSprite, new[] { orbitalCasterPrefab, phaseWeaverPrefab }, null, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, false, false, root =>
            {
                GameObject beggar = Object.Instantiate(dustBeggarPrefab, root.transform);
                beggar.transform.localPosition = new Vector3(2.15f, 0.15f, 0f);
                GameObject oracle = Object.Instantiate(fortuneAltarPrefab, root.transform);
                oracle.transform.localPosition = new Vector3(-2.15f, 0.15f, 0f);
            });
            GameObject stdChallenge = BuildStandardVariant("Island_Standard_Challenge", islandSprite, barrierSprite, rockSprite, new[] { voidChaserPrefab, radialPulsarPrefab }, null, rockPrefab, tintedRockPrefab, crystalPrefab, roomRewardPrefab, false, false, root =>
            {
                GameObject shrine = Object.Instantiate(challengeShrinePrefab, root.transform);
                shrine.transform.localPosition = new Vector3(0f, -1.55f, 0f);
                GameObject slot = Object.Instantiate(slotMachinePrefab, root.transform);
                slot.transform.localPosition = new Vector3(-2.3f, 0.2f, 0f);
                GameObject t1 = Object.Instantiate(grimaceTurretPrefab, root.transform);
                t1.transform.localPosition = new Vector3(0f, 2.0f, 0f);
            });
            var standardVariants = new[] { stdCross, stdLava, stdSplit, stdSwarm, stdBloodAltar, stdRemnant, stdChallenge };

            GameObject minibossIsland = BuildIslandPrefab("Island_Miniboss", islandSprite, barrierSprite, rockSprite, RoomType.Miniboss, new[] { minibossPrefab, minibossSolarPrefab, minibossWraithPrefab }, lavaPrefab, null, null);
            GameObject relicIsland = BuildIslandPrefab("Island_Relic", islandSprite, barrierSprite, rockSprite, RoomType.Relic, null, null, null, lockedRelicPedestalPrefab, root =>
            {
                GameObject mimic = Object.Instantiate(spikedChestPrefab, root.transform);
                mimic.transform.localPosition = new Vector3(-2.1f, -1.25f, 0f);
                GameObject crimson = Object.Instantiate(crimsonChestPrefab, root.transform);
                crimson.transform.localPosition = new Vector3(2.1f, -1.25f, 0f);

                GameObject relicRerollObj = new GameObject("RelicRestockAltar");
                relicRerollObj.transform.SetParent(root.transform, false);
                relicRerollObj.transform.localPosition = new Vector3(0f, -1.55f, 0f);
                CircleCollider2D relicRerollCol = relicRerollObj.AddComponent<CircleCollider2D>();
                relicRerollCol.isTrigger = true;
                relicRerollCol.radius = 0.65f;
                ShopRerollAltar2D relicReroll = relicRerollObj.AddComponent<ShopRerollAltar2D>();
                relicReroll.canJamAfterUse = true;
                relicReroll.worldLabel = CreateWorldLabel(relicRerollObj.transform, "RelicRerollLabel", new Vector3(0f, 0.7f, 0f), 2.0f, new Color(1f, 0.85f, 0.4f));
            });
            GameObject effigyPrefab = BuildShopkeeperEffigyPrefab(effigySprite, new List<GameObject> { dustPickupPrefab, keyPickupPrefab }, dustPickupPrefab, voidAshPickupPrefab);
            GameObject shopIsland = BuildShopIslandPrefab(islandSprite, barrierSprite, rockSprite, altarSprite, dustPickupPrefab, effigyPrefab, relicPedestalPrefab, minibossSolarPrefab, relicMerchantsSeal, allRelics, allActiveRelics, allPixies, allEchoes);
            GameObject prayerIsland = BuildIslandPrefab("Island_Prayer", islandSprite, barrierSprite, rockSprite, RoomType.Prayer, null, null, null, prayerAltarPrefab, root =>
            {
                GameObject bank = Object.Instantiate(bloodBankPrefab, root.transform);
                bank.transform.localPosition = new Vector3(-2.25f, 0.25f, 0f);
                GameObject brazier = Object.Instantiate(soulBrazierPrefab, root.transform);
                brazier.transform.localPosition = new Vector3(2.25f, 0.25f, 0f);
                GameObject sacPad = Object.Instantiate(sacrificePadPrefab, root.transform);
                sacPad.transform.localPosition = new Vector3(0f, -1.65f, 0f);
                GameObject statue = Object.Instantiate(prayerStatuePrefab, root.transform);
                statue.transform.localPosition = new Vector3(0f, 1.85f, 0f);
            });
            GameObject secretIsland = BuildIslandPrefab("Island_Secret", islandSprite, barrierSprite, rockSprite, RoomType.Secret, null, null, tintedRockPrefab, goldenChestPrefab, root =>
            {
                GameObject beggar = Object.Instantiate(dustBeggarPrefab, root.transform);
                beggar.transform.localPosition = new Vector3(2.15f, 0.15f, 0f);
                GameObject oracle = Object.Instantiate(fortuneAltarPrefab, root.transform);
                oracle.transform.localPosition = new Vector3(-2.15f, 0.15f, 0f);
                GameObject effigy = Object.Instantiate(effigyPrefab, root.transform);
                effigy.transform.localPosition = new Vector3(0f, -1.75f, 0f);
                GameObject slot = Object.Instantiate(slotMachinePrefab, root.transform);
                slot.transform.localPosition = new Vector3(0f, 1.85f, 0f);
            });
            GameObject sanctumIsland = BuildIslandPrefab("Island_Sanctum", islandSprite, barrierSprite, rockSprite, RoomType.Sanctum, null, null, null, relicPedestalPrefab, root =>
            {
                if (root.TryGetComponent(out SpriteRenderer sr)) sr.color = new Color(0.65f, 0.86f, 1f, 1f);
                CreateWorldLabel(root.transform, "SanctumTitle", new Vector3(0f, 1.95f, 0f), 2.2f, new Color(0.55f, 0.92f, 1f)).text = "PLANETARIUM OF ~";
                GameObject sf1 = Object.Instantiate(soulFirePickupPrefab, root.transform);
                sf1.transform.localPosition = new Vector3(-2.1f, 0.25f, 0f);
                GameObject sf2 = Object.Instantiate(soulFirePickupPrefab, root.transform);
                sf2.transform.localPosition = new Vector3(2.1f, 0.25f, 0f);
                GameObject st1 = Object.Instantiate(starNodePrefab, root.transform);
                st1.transform.localPosition = new Vector3(-2.1f, -1.35f, 0f);
                GameObject st2 = Object.Instantiate(starNodePrefab, root.transform);
                st2.transform.localPosition = new Vector3(2.1f, -1.35f, 0f);
                GameObject dice = Object.Instantiate(astralDiceAltarPrefab, root.transform);
                dice.transform.localPosition = new Vector3(0f, -1.55f, 0f);
            });
            GameObject curseIsland = BuildIslandPrefab("Island_Curse", islandSprite, barrierSprite, rockSprite, RoomType.Curse, null, null, null, null, root =>
            {
                if (root.TryGetComponent(out SpriteRenderer sr)) sr.color = new Color(0.65f, 0.28f, 0.42f, 1f);
                CreateWorldLabel(root.transform, "CurseTitle", new Vector3(0f, 1.95f, 0f), 2.2f, new Color(0.95f, 0.28f, 0.42f)).text = "CURSED CHAMBER [THORNS]";
                GameObject cc1 = Object.Instantiate(crimsonChestPrefab, root.transform);
                cc1.transform.localPosition = new Vector3(-1.4f, 0.25f, 0f);
                GameObject cc2 = Object.Instantiate(crimsonChestPrefab, root.transform);
                cc2.transform.localPosition = new Vector3(1.4f, 0.25f, 0f);
                GameObject va = Object.Instantiate(voidAshPickupPrefab, root.transform);
                va.transform.localPosition = new Vector3(0f, -1.25f, 0f);
                GameObject cap = Object.Instantiate(capsuleWorldPrefab, root.transform);
                cap.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            });
            GameObject arcadeIsland = BuildIslandPrefab("Island_Arcade", islandSprite, barrierSprite, rockSprite, RoomType.Arcade, null, null, null, null, root =>
            {
                if (root.TryGetComponent(out SpriteRenderer sr)) sr.color = new Color(0.95f, 0.85f, 0.58f, 1f);
                CreateWorldLabel(root.transform, "ArcadeTitle", new Vector3(0f, 2.0f, 0f), 2.2f, new Color(1f, 0.82f, 0.28f)).text = "COSMIC PARLOR (ARCADE)";
                GameObject slot = Object.Instantiate(slotMachinePrefab, root.transform);
                slot.transform.localPosition = new Vector3(-2.15f, 0.8f, 0f);
                GameObject bank = Object.Instantiate(bloodBankPrefab, root.transform);
                bank.transform.localPosition = new Vector3(2.15f, 0.8f, 0f);
                GameObject oracle = Object.Instantiate(fortuneAltarPrefab, root.transform);
                oracle.transform.localPosition = new Vector3(-2.15f, -1.1f, 0f);
                GameObject dustBeg = Object.Instantiate(dustBeggarPrefab, root.transform);
                dustBeg.transform.localPosition = new Vector3(2.15f, -1.1f, 0f);
                GameObject chest = Object.Instantiate(freeChestPrefab, root.transform);
                chest.transform.localPosition = new Vector3(0f, -0.15f, 0f);
            });

            GameObject bossIslandLife = BuildIslandPrefab("Island_Boss_Life", islandSprite, barrierSprite, rockSprite, RoomType.Boss, new[] { bossSolarisPrefab }, lavaPrefab, null, null);
            GameObject bossIslandDeath = BuildIslandPrefab("Island_Boss_Death", islandSprite, barrierSprite, rockSprite, RoomType.Boss, new[] { bossDeathPrefab }, null, null, null);
            GameObject bossIslandElements = BuildIslandPrefab("Island_Boss_Elements", islandSprite, barrierSprite, rockSprite, RoomType.Boss, new[] { bossElementsPrefab }, lavaPrefab, null, null);
            GameObject bossIslandFate = BuildIslandPrefab("Island_Boss_Fate", islandSprite, barrierSprite, rockSprite, RoomType.Boss, new[] { bossFatePrefab }, null, null, null);
            GameObject bossIslandDreams = BuildIslandPrefab("Island_Boss_Dreams", islandSprite, barrierSprite, rockSprite, RoomType.Boss, new[] { bossDreamsPrefab }, null, null, null);

            // 4. Create Scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Starfield Void Backdrop
            GameObject starfieldObj = new GameObject("CosmicStarfield2D");
            StarfieldBackground2D starfield = starfieldObj.AddComponent<StarfieldBackground2D>();
            starfield.starSprite = starNodeSprite;

            // Camera
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.8f;
            cam.backgroundColor = new Color(0.03f, 0.03f, 0.08f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            CosmicCamera2D camCtrl = camObj.AddComponent<CosmicCamera2D>();
            camCtrl.roomLockMode = true;

            // Player
            GameObject playerObj = BuildScenePlayer(
                playerSprite,
                pixieOrbPrefab,
                playerProjPrefab,
                bombPrefab,
                fallbackHymn,
                weepingHymn,
                relic32,
                pixieLumis,
                echo32,
                activePillar,
                starNodePrefab,
                astralDecoyPrefab,
                wispMinionPrefab,
                echoWorldPrefab,
                capsuleWorldPrefab,
                allBlessings
            );
            camCtrl.target = playerObj.transform;
            camCtrl.siblingController = playerObj.GetComponent<SiblingController2D>();

            // Floor Generator (Each God Aspect uses its own themed Boss Island)
            GameObject genObj = new GameObject("CosmicFloorGenerator2D");
            CosmicFloorGenerator2D floorGen = genObj.AddComponent<CosmicFloorGenerator2D>();
            floorGen.roomSpacing = 22f;
            floorGen.lightBridgePrefab = lightBridgePrefab;
            var bossByGod = new Dictionary<GodAspect, GameObject>
            {
                { GodAspect.Life, bossIslandLife },
                { GodAspect.Death, bossIslandDeath },
                { GodAspect.Elements, bossIslandElements },
                { GodAspect.Fate, bossIslandFate },
                { GodAspect.Dreams, bossIslandDreams }
            };
            floorGen.godThemes = new List<CosmicFloorGenerator2D.GodThemePrefabs>();
            foreach (var kvp in bossByGod)
            {
                floorGen.godThemes.Add(new CosmicFloorGenerator2D.GodThemePrefabs
                {
                    god = kvp.Key,
                    startRoomPrefab = startIsland,
                    standardRoomPrefabs = standardVariants,
                    minibossRoomPrefab = minibossIsland,
                    relicRoomPrefab = relicIsland,
                    shopRoomPrefab = shopIsland,
                    prayerRoomPrefab = prayerIsland,
                    bossRoomPrefab = kvp.Value,
                    secretRoomPrefab = secretIsland,
                    sanctumRoomPrefab = sanctumIsland,
                    curseRoomPrefab = curseIsland,
                    arcadeRoomPrefab = arcadeIsland
                });
            }

            // Damage Number Spawner, Audio Manager, VFX Spawner, Floor Curse & Solar Darkness Manager
            GameObject fxMgr = new GameObject("CosmicCombatManagers");
            fxMgr.AddComponent<DamageNumberSpawner>();
            fxMgr.AddComponent<CosmicAudioManager>();
            fxMgr.AddComponent<FloorCurseManager>();
            fxMgr.AddComponent<AstralCapsuleSystem>();
            CosmicVFXSpawner vfx = fxMgr.AddComponent<CosmicVFXSpawner>();
            vfx.pixelSparkSprite = uiWhiteSprite;
            SolarDarknessManager2D darknessMgr = fxMgr.AddComponent<SolarDarknessManager2D>();
            darknessMgr.playerHealth = playerObj.GetComponent<CosmicHealth>();

            // HUD Canvas + Minimap + Boss HP Bar + Modal UI + Run Manager
            BuildHUDAndRunManager(uiWhiteSprite, uiVignetteSprite, uiCardFrameSprite, playerObj, floorGen, darknessMgr, allCharacters, charDeath);

            // Save Scene & Register in Build Settings
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"CosmicMythos 2D prototype built and saved to {ScenePath}. Press Play to test!");
        }

        private static GameObject BuildScenePlayer(
            Sprite playerSprite,
            GameObject pixieOrbPrefab,
            GameObject projPrefab,
            GameObject bombPrefab,
            HymnAttackData fallbackHymn,
            HymnAttackData weepingHymn,
            EmotionItemData starterRelic,
            PixieData starterPixie,
            EchoConsumableData starterEcho,
            ActiveRelicData starterActive,
            GameObject starNodePrefab,
            GameObject astralDecoyPrefab,
            GameObject wispMinionPrefab,
            GameObject echoDropPrefab,
            GameObject capsuleDropPrefab,
            List<GodBlessingData> allBoons)
        {
            GameObject player = new GameObject("Player_Sibling");
            player.tag = "Player";

            SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = playerSprite;
            sr.sortingOrder = 1000;
            player.AddComponent<TopDownYSort>();

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            CosmicHealth health = player.AddComponent<CosmicHealth>();
            health.isPlayer = true;
            health.maxHealth = 100f;
            health.maxSoulFire = 100f;
            health.startingSoulFire = 25f;
            health.targetSpriteRenderer = sr;

            player.AddComponent<RunCurrencyWallet>();
            SiblingStats stats = player.AddComponent<SiblingStats>();
            stats.basePower = 24f;

            SiblingInventory inv = player.AddComponent<SiblingInventory>();
            inv.collectedRelics.Add(starterRelic);

            PixieHolder pixie = player.AddComponent<PixieHolder>();
            pixie.pixieOrbVisualPrefab = pixieOrbPrefab;
            pixie.equippedPixies.Add(starterPixie);

            HymnDeckController deck = player.AddComponent<HymnDeckController>();
            deck.starterHymn = fallbackHymn;
            deck.equippedHymns.Add(new HymnDeckController.RuntimeHymnSlot(fallbackHymn, 0));
            deck.equippedHymns.Add(new HymnDeckController.RuntimeHymnSlot(weepingHymn, 0));
            deck.activeSlotIndex = 1;

            EchoHolder echo = player.AddComponent<EchoHolder>();
            echo.heldEcho = starterEcho;
            echo.echoDropPrefab = echoDropPrefab;
            echo.capsuleDropPrefab = capsuleDropPrefab;

            ActiveRelicHolder active = player.AddComponent<ActiveRelicHolder>();
            active.equippedActiveRelic = starterActive;
            active.currentCharge = starterActive.maxChargeRequirement;

            ShatterSparkDeployer2D deployer = player.AddComponent<ShatterSparkDeployer2D>();
            deployer.shatterSparkPrefab = bombPrefab;

            SiblingController2D ctrl = player.AddComponent<SiblingController2D>();
            ctrl.fallbackProjectilePrefab = projPrefab;

            SiblingSignaturePassive sig = player.AddComponent<SiblingSignaturePassive>();
            sig.activeAspect = GodAspect.Death;
            sig.starNodePrefab = starNodePrefab;
            sig.astralDecoyPrefab = astralDecoyPrefab;

            DevotionThresholdManager devMgr = player.AddComponent<DevotionThresholdManager>();
            devMgr.wispMinionPrefab = wispMinionPrefab;
            devMgr.thresholdBoons = new List<DevotionThresholdManager.DevotionBoonEntry>();
            for (int i = 0; i < allBoons.Count; i++)
            {
                devMgr.thresholdBoons.Add(new DevotionThresholdManager.DevotionBoonEntry
                {
                    god = allBoons[i].patronGod,
                    requiredDevotion = 3,
                    boonBlessing = allBoons[i]
                });
            }

            player.AddComponent<SynergyDetector>();
            player.AddComponent<MantleShieldHalo2D>();
            return player;
        }

        private static void BuildHUDAndRunManager(
            Sprite uiWhite,
            Sprite uiVignette,
            Sprite uiCardFrame,
            GameObject playerObj,
            CosmicFloorGenerator2D floorGen,
            SolarDarknessManager2D darknessMgr,
            List<SiblingCharacterData> playableCharacters,
            SiblingCharacterData defaultCharacter)
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject esObj = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                esObj.name = "EventSystem";
            }

            GameObject canvasObj = new GameObject("CosmicHUD_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Darkness vignette (radial spotlight mask)
            GameObject vigObj = CreateUIRect("DarknessVignette", canvasObj.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image vigImg = vigObj.AddComponent<Image>();
            vigImg.sprite = uiVignette != null ? uiVignette : uiWhite;
            vigImg.color = new Color(0f, 0f, 0f, 0f);
            vigImg.raycastTarget = false;
            darknessMgr.darknessVignetteOverlay = vigImg;

            GameObject flashObj = CreateUIRect("HitFlashOverlay", canvasObj.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image flashImg = flashObj.AddComponent<Image>();
            flashImg.sprite = uiWhite;
            flashImg.color = new Color(1f, 0.2f, 0.2f, 0f);
            flashImg.raycastTarget = false;

            CosmicHUDController hud = canvasObj.AddComponent<CosmicHUDController>();
            hud.hitFlashOverlay = flashImg;
            hud.playerHealth = playerObj.GetComponent<CosmicHealth>();
            hud.playerInventory = playerObj.GetComponent<SiblingInventory>();
            hud.playerDeck = playerObj.GetComponent<HymnDeckController>();
            hud.playerWallet = playerObj.GetComponent<RunCurrencyWallet>();
            hud.playerEchoHolder = playerObj.GetComponent<EchoHolder>();
            hud.playerActiveRelic = playerObj.GetComponent<ActiveRelicHolder>();
            hud.playerPixieHolder = playerObj.GetComponent<PixieHolder>();
            hud.playerSignature = playerObj.GetComponent<SiblingSignaturePassive>();
            hud.playerStats = playerObj.GetComponent<SiblingStats>();

            // Top-Left: Echo + Active Relic + Pixie + Signature + Dust/Keys/Sparks + Collected Relics Bar
            GameObject topLeft = CreateUIRect("TopLeft_Panel", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(145, -170), new Vector2(270, 310));
            GameObject echoBox = CreateUIRect("EchoIcon", topLeft.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -26), new Vector2(44, 44));
            hud.echoIconImage = echoBox.AddComponent<Image>();
            hud.echoNameText = CreateTMP("EchoText", topLeft.transform, new Vector2(145, -26), new Vector2(205, 28), "1-Use Echo", 17, TextAlignmentOptions.Left);

            GameObject activeBox = CreateUIRect("ActiveRelicIcon", topLeft.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -76), new Vector2(44, 44));
            hud.activeRelicIconImage = activeBox.AddComponent<Image>();
            hud.activeRelicChargeText = CreateTMP("ActiveRelicText", topLeft.transform, new Vector2(145, -76), new Vector2(205, 28), "[R] Active", 16, TextAlignmentOptions.Left);

            hud.pixieStatusText = CreateTMP("PixieText", topLeft.transform, new Vector2(120, -114), new Vector2(220, 24), "Pixie: Lumis", 16, TextAlignmentOptions.Left);
            hud.pixieStatusText.color = new Color(0.55f, 0.95f, 1f);

            hud.signatureStatusText = CreateTMP("SignatureText", topLeft.transform, new Vector2(120, -140), new Vector2(220, 24), "Star Tear: 0/8", 15, TextAlignmentOptions.Left);
            hud.signatureStatusText.color = new Color(1f, 0.85f, 0.45f);

            hud.dustText = CreateTMP("DustText", topLeft.transform, new Vector2(120, -174), new Vector2(200, 26), "Dust: 15", 20, TextAlignmentOptions.Left);
            hud.keysText = CreateTMP("KeysText", topLeft.transform, new Vector2(120, -204), new Vector2(200, 26), "Keys: 1", 20, TextAlignmentOptions.Left);
            hud.sparksText = CreateTMP("SparksText", topLeft.transform, new Vector2(120, -234), new Vector2(200, 26), "Sparks: 2", 20, TextAlignmentOptions.Left);

            GameObject relicBar = CreateUIRect("CollectedRelicsBar", topLeft.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(125, -278), new Vector2(240, 38));
            HorizontalLayoutGroup relicHlg = relicBar.AddComponent<HorizontalLayoutGroup>();
            relicHlg.spacing = 6f;
            relicHlg.childControlWidth = false;
            relicHlg.childControlHeight = false;
            hud.relicIconContainer = relicBar.transform;
            GameObject relicIconTemplate = new GameObject("RelicIconUI", typeof(RectTransform), typeof(Image));
            relicIconTemplate.GetComponent<RectTransform>().sizeDelta = new Vector2(30, 30);
            relicIconTemplate.GetComponent<Image>().sprite = uiWhite;
            hud.relicIconPrefab = SaveAsPrefab(relicIconTemplate, PrefabFolder + "/UI_RelicIcon.prefab");

            // Mid-Left: Isaac Found HUD Live Stats
            GameObject foundPanel = CreateUIRect("FoundStatsPanel", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(108, -428), new Vector2(180, 168));
            Image foundBg = foundPanel.AddComponent<Image>();
            foundBg.sprite = uiWhite;
            foundBg.color = new Color(0.05f, 0.07f, 0.14f, 0.62f);
            hud.foundStatsText = CreateTMP("FoundStatsText", foundPanel.transform, new Vector2(6, 0), new Vector2(164, 156), "PWR  24.0", 14, TextAlignmentOptions.Left);
            hud.foundStatsText.color = new Color(0.86f, 0.92f, 1f, 0.92f);

            // Top-Center: Floor Banner + Player HP + Soul Fire Health Window + Boss HP Bar
            hud.chapterTitleText = CreateTMP("FloorBanner", canvasObj.transform, new Vector2(0, -24), new Vector2(520, 34), "FLOOR 1", 22, TextAlignmentOptions.Center, new Vector2(0.5f, 1f));
            Slider playerHpSlider = CreateBarSlider("PlayerHealthSlider", canvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0, -56), new Vector2(260, 18), new Color(0.85f, 0.25f, 0.35f), uiWhite);
            hud.healthSlider = playerHpSlider;
            hud.healthText = CreateTMP("PlayerHPText", playerHpSlider.transform, Vector2.zero, new Vector2(200, 20), "100 / 100", 14, TextAlignmentOptions.Center);

            GameObject soulFireWindow = CreateUIRect("SoulFireHealthWindow", canvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(260, 22));
            Image sfWindowBg = soulFireWindow.AddComponent<Image>();
            sfWindowBg.sprite = uiWhite;
            sfWindowBg.color = new Color(0.05f, 0.08f, 0.18f, 0.85f);
            Slider soulFireSlider = CreateBarSlider("SoulFireSlider", soulFireWindow.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(252, 16), new Color(0.42f, 0.68f, 1f), uiWhite);
            hud.soulFireWindowRoot = soulFireWindow;
            hud.soulFireSlider = soulFireSlider;
            hud.soulFireText = CreateTMP("SoulFireText", soulFireSlider.transform, Vector2.zero, new Vector2(230, 18), "Soul Fire: 25 / 100", 12, TextAlignmentOptions.Center);
            hud.runTimerText = CreateTMP("RunTimerText", canvasObj.transform, new Vector2(0, -104), new Vector2(400, 20), "00:00  |  Rooms: 0", 14, TextAlignmentOptions.Center, new Vector2(0.5f, 1f));
            hud.runTimerText.color = new Color(0.75f, 0.85f, 1f, 0.9f);

            // Boss Health Bar
            GameObject bossBarRoot = CreateUIRect("BossHealthBarRoot", canvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -148), new Vector2(560, 50));
            BossHealthBarUI bossBarUI = canvasObj.AddComponent<BossHealthBarUI>();
            bossBarUI.barRoot = bossBarRoot;
            bossBarUI.bossTitleText = CreateTMP("BossTitle", bossBarRoot.transform, new Vector2(0, 18), new Vector2(540, 28), "SOLARIS, THE BLINDING GRIEF", 22, TextAlignmentOptions.Center);
            bossBarUI.healthSlider = CreateBarSlider("BossSlider", bossBarRoot.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(520, 20), new Color(0.85f, 0.18f, 0.2f), uiWhite);

            // Top-Right: Minimap + Devotion Panel
            GameObject minimapPanel = CreateUIRect("MinimapPanel", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-135, -125), new Vector2(230, 210));
            Image mmBg = minimapPanel.AddComponent<Image>();
            mmBg.sprite = uiWhite;
            mmBg.color = new Color(0.05f, 0.07f, 0.14f, 0.8f);

            GameObject tilePrefab = BuildMinimapTilePrefab(uiWhite);
            CosmicMinimapUI minimap = canvasObj.AddComponent<CosmicMinimapUI>();
            minimap.floorGenerator = floorGen;
            minimap.mapContainer = minimapPanel.GetComponent<RectTransform>();
            minimap.roomTilePrefab = tilePrefab;

            var helpHint = CreateTMP("ControlsHint", canvasObj.transform, new Vector2(-140, 22), new Vector2(260, 24), "[Esc] Stats/Hub  |  [M] Map", 13, TextAlignmentOptions.Right, new Vector2(1f, 0f));
            helpHint.color = new Color(0.75f, 0.8f, 0.95f, 0.7f);

            GameObject devPanel = CreateUIRect("DevotionPanel", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-135, -310), new Vector2(230, 150));
            Image devBg = devPanel.AddComponent<Image>();
            devBg.sprite = uiWhite;
            devBg.color = new Color(0.05f, 0.07f, 0.14f, 0.8f);
            CreateTMP("DevotionHeader", devPanel.transform, new Vector2(0, 55), new Vector2(200, 24), "DEVOTION:", 18, TextAlignmentOptions.Center);
            hud.lifeDevotionText = CreateTMP("LifeDev", devPanel.transform, new Vector2(0, 28), new Vector2(190, 22), "Life 0", 17, TextAlignmentOptions.Left);
            hud.lifeDevotionText.color = new Color(0.45f, 0.95f, 0.45f);
            hud.deathDevotionText = CreateTMP("DeathDev", devPanel.transform, new Vector2(0, 4), new Vector2(190, 22), "Death 0", 17, TextAlignmentOptions.Left);
            hud.deathDevotionText.color = new Color(0.95f, 0.35f, 0.35f);
            hud.elementsDevotionText = CreateTMP("ElemDev", devPanel.transform, new Vector2(0, -20), new Vector2(190, 22), "Elements 0", 17, TextAlignmentOptions.Left);
            hud.elementsDevotionText.color = new Color(0.45f, 0.85f, 1f);
            hud.fateDevotionText = CreateTMP("FateDev", devPanel.transform, new Vector2(0, -44), new Vector2(190, 22), "Fate 0", 17, TextAlignmentOptions.Left);
            hud.fateDevotionText.color = new Color(1f, 0.85f, 0.35f);
            hud.dreamsDevotionText = CreateTMP("DreamsDev", devPanel.transform, new Vector2(0, -68), new Vector2(190, 22), "Dreams 0", 17, TextAlignmentOptions.Left);
            hud.dreamsDevotionText.color = new Color(0.8f, 0.55f, 1f);

            // Bottom-Left: Fanned Hymn Deck
            GameObject deckContainer = CreateUIRect("HymnDeckContainer", canvasObj.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(210, 125), new Vector2(360, 160));
            hud.hymnDeckContainer = deckContainer.transform;
            hud.hymnSlotUIPrefab = BuildHymnCardSlotUIPrefab(uiWhite, uiCardFrame);
            hud.activeHymnChargeBar = CreateBarSlider("ActiveChargeBar", canvasObj.transform, new Vector2(0, 0), new Vector2(210, 26), new Vector2(180, 16), new Color(0.3f, 0.9f, 1f), uiWhite);
            hud.activeHymnChargeLabel = CreateTMP("ActiveChargeLabel", hud.activeHymnChargeBar.transform, Vector2.zero, new Vector2(180, 20), "3/3 Charges", 13, TextAlignmentOptions.Center);

            // Bottom-Center: Contextual [F] Interaction Prompt
            GameObject promptObj = CreateUIRect("InteractionPromptPanel", canvasObj.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 56), new Vector2(460, 42));
            Image promptBg = promptObj.AddComponent<Image>();
            promptBg.sprite = uiWhite;
            promptBg.color = new Color(0.05f, 0.07f, 0.16f, 0.88f);
            InteractionPromptHUD promptHud = canvasObj.AddComponent<InteractionPromptHUD>();
            promptHud.promptRoot = promptObj;
            promptHud.promptText = CreateTMP("PromptText", promptObj.transform, Vector2.zero, new Vector2(440, 32), "[F] Interact", 17, TextAlignmentOptions.Center);

            // Modal UIs: Pickup Banner, Hymn Draft, Shop Forge, Pause/Stats, Character Select, Run Summary
            CosmicModalUIController modal = canvasObj.AddComponent<CosmicModalUIController>();

            GameObject bannerObj = CreateUIRect("PickupBanner", canvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -195), new Vector2(540, 74));
            Image bannerBg = bannerObj.AddComponent<Image>();
            bannerBg.sprite = uiWhite;
            bannerBg.color = new Color(0.05f, 0.06f, 0.14f, 0.92f);
            modal.pickupBannerRoot = bannerObj;
            modal.pickupTitleText = CreateTMP("BannerTitle", bannerObj.transform, new Vector2(0, 14), new Vector2(500, 32), "ITEM ACQUIRED", 24, TextAlignmentOptions.Center);
            modal.pickupTitleText.color = new Color(1f, 0.88f, 0.4f);
            modal.pickupSubtitleText = CreateTMP("BannerSubtitle", bannerObj.transform, new Vector2(0, -16), new Vector2(500, 26), "Effect description", 15, TextAlignmentOptions.Center);

            // Draft Panel
            GameObject draftPanel = CreateModalBackdrop("HymnDraftPanel", canvasObj.transform, uiWhite, new Vector2(760, 380));
            CreateTMP("DraftHeader", draftPanel.transform, new Vector2(0, 150), new Vector2(600, 36), "CHOOSE A HYMN", 26, TextAlignmentOptions.Center);
            GameObject draftRow = CreateUIRect("DraftCardRow", draftPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -15), new Vector2(700, 250));
            HorizontalLayoutGroup hlg = draftRow.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 20f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            modal.draftPanel = draftPanel;
            modal.draftCardContainer = draftRow.transform;
            modal.draftCardPrefab = BuildDraftCardChoicePrefab(uiWhite, uiCardFrame);

            // Forge Panel
            GameObject forgePanel = CreateModalBackdrop("ShopForgePanel", canvasObj.transform, uiWhite, new Vector2(640, 440));
            CreateTMP("ForgeHeader", forgePanel.transform, new Vector2(0, 185), new Vector2(560, 36), "COSMIC FORGE — UPGRADE OR PURGE", 22, TextAlignmentOptions.Center);
            modal.forgeDustText = CreateTMP("ForgeDust", forgePanel.transform, new Vector2(0, 148), new Vector2(400, 26), "Cosmic Dust: 0", 17, TextAlignmentOptions.Center);
            GameObject forgeCol = CreateUIRect("ForgeList", forgePanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(580, 260));
            VerticalLayoutGroup forgeVlg = forgeCol.AddComponent<VerticalLayoutGroup>();
            forgeVlg.spacing = 8f;
            forgeVlg.childAlignment = TextAnchor.UpperCenter;
            modal.forgePanel = forgePanel;
            modal.forgeCardContainer = forgeCol.transform;
            modal.forgeSlotPrefab = BuildForgeSlotPrefab(uiWhite);
            modal.forgeCloseButton = CreateUIButton("CloseForgeBtn", forgePanel.transform, new Vector2(0, -180), new Vector2(160, 38), "Leave Forge", uiWhite);

            // Pause / Stats & Build Codex Panel (Esc)
            GameObject pausePanel = CreateModalBackdrop("PausePanel", canvasObj.transform, uiWhite, new Vector2(760, 540));
            CreateTMP("PauseHeader", pausePanel.transform, new Vector2(0, 235), new Vector2(560, 36), "PAUSED — SIBLING STATS & BUILD CODEX", 24, TextAlignmentOptions.Center);
            modal.pauseStatsText = CreateTMP("PauseStats", pausePanel.transform, new Vector2(-175, 65), new Vector2(330, 260), "", 16, TextAlignmentOptions.TopLeft);
            modal.pauseCodexText = CreateTMP("PauseCodex", pausePanel.transform, new Vector2(175, 65), new Vector2(350, 260), "", 15, TextAlignmentOptions.TopLeft);
            modal.pauseResumeButton = CreateUIButton("ResumeBtn", pausePanel.transform, new Vector2(0, -105), new Vector2(220, 36), "Resume (Esc)", uiWhite);
            modal.pauseRestartButton = CreateUIButton("RestartBtn", pausePanel.transform, new Vector2(0, -148), new Vector2(220, 36), "Restart Run", uiWhite);
            modal.pauseCharSelectButton = CreateUIButton("CharSelBtn", pausePanel.transform, new Vector2(0, -191), new Vector2(220, 36), "Switch Sibling", uiWhite);
            modal.pausePillarHubButton = CreateUIButton("PillarHubBtn", pausePanel.transform, new Vector2(0, -234), new Vector2(220, 36), "Pillar Hub (Starlight)", uiWhite);
            modal.pausePanel = pausePanel;

            // Pillar Hub Starlight Upgrades & Secrets Panel
            GameObject hubPanel = CreateModalBackdrop("PillarHubPanel", canvasObj.transform, uiWhite, new Vector2(720, 560));
            CreateTMP("HubHeader", hubPanel.transform, new Vector2(0, 244), new Vector2(580, 34), "THE 5 PILLARS — STARLIGHT UPGRADES", 24, TextAlignmentOptions.Center);
            modal.hubStarlightText = CreateTMP("HubStarlight", hubPanel.transform, new Vector2(0, 210), new Vector2(560, 26), "Saved Starlight: 0", 18, TextAlignmentOptions.Center);
            modal.hubStarlightText.color = new Color(0.55f, 0.9f, 1f);
            GameObject hubCol = CreateUIRect("HubUpgradeList", hubPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 62), new Vector2(640, 240));
            VerticalLayoutGroup hubVlg = hubCol.AddComponent<VerticalLayoutGroup>();
            hubVlg.spacing = 10f;
            hubVlg.childAlignment = TextAnchor.UpperCenter;
            modal.pillarHubPanel = hubPanel;
            modal.hubUpgradeContainer = hubCol.transform;
            modal.hubUpgradeButtonPrefab = SaveAsPrefab(CreateUIButton("HubUpgPrefab", hubPanel.transform, Vector2.zero, new Vector2(580, 50), "Upgrade", uiWhite).gameObject, PrefabFolder + "/UI_HubUpgradeOption.prefab");
            modal.hubSecretsText = CreateTMP("SecretsText", hubPanel.transform, new Vector2(0, -135), new Vector2(640, 130), "", 14, TextAlignmentOptions.TopLeft);
            modal.hubSecretsText.color = new Color(0.92f, 0.88f, 0.72f);
            modal.hubCloseButton = CreateUIButton("CloseHubBtn", hubPanel.transform, new Vector2(0, -242), new Vector2(180, 38), "Return", uiWhite);

            // Character Select Panel
            GameObject charPanel = CreateModalBackdrop("CharacterSelectPanel", canvasObj.transform, uiWhite, new Vector2(680, 540));
            CreateTMP("CharHeader", charPanel.transform, new Vector2(0, 238), new Vector2(560, 36), "CHOOSE YOUR SIBLING", 26, TextAlignmentOptions.Center);
            modal.characterSeedInput = CreateSeedInputField(charPanel.transform, new Vector2(0, 196), new Vector2(320, 34), uiWhite);
            GameObject charCol = CreateUIRect("CharList", charPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -32), new Vector2(620, 380));
            VerticalLayoutGroup charVlg = charCol.AddComponent<VerticalLayoutGroup>();
            charVlg.spacing = 10f;
            charVlg.childAlignment = TextAnchor.UpperCenter;
            modal.characterSelectPanel = charPanel;
            modal.characterListContainer = charCol.transform;
            Button charOptBtn = CreateUIButton("CharOptionPrefab", charPanel.transform, Vector2.zero, new Vector2(580, 62), "Sibling", uiWhite);
            GameObject charPortrait = CreateUIRect("Portrait", charOptBtn.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(32f, 0f), new Vector2(44f, 44f));
            Image charPortraitImg = charPortrait.AddComponent<Image>();
            charPortraitImg.sprite = uiWhite;
            charPortraitImg.preserveAspect = true;
            TextMeshProUGUI charBtnTmp = charOptBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (charBtnTmp != null)
            {
                RectTransform lblRect = charBtnTmp.GetComponent<RectTransform>();
                lblRect.offsetMin = new Vector2(62f, 4f);
                lblRect.offsetMax = new Vector2(-12f, -4f);
            }
            modal.characterButtonPrefab = SaveAsPrefab(charOptBtn.gameObject, PrefabFolder + "/UI_CharacterOption.prefab");
            charPanel.SetActive(false);

            // Run Summary Panel (Death / Victory)
            GameObject sumPanel = CreateModalBackdrop("RunSummaryPanel", canvasObj.transform, uiWhite, new Vector2(580, 420));
            modal.summaryTitleText = CreateTMP("SumTitle", sumPanel.transform, new Vector2(0, 152), new Vector2(520, 40), "THE COSMOS REBORN", 24, TextAlignmentOptions.Center);
            modal.summaryBodyText = CreateTMP("SumBody", sumPanel.transform, new Vector2(0, 45), new Vector2(460, 140), "", 19, TextAlignmentOptions.Center);
            modal.summaryRestartButton = CreateUIButton("SumRestartBtn", sumPanel.transform, new Vector2(-175, -95), new Vector2(155, 42), "New Run", uiWhite);
            modal.summaryCharSelectButton = CreateUIButton("SumCharBtn", sumPanel.transform, new Vector2(0, -95), new Vector2(155, 42), "Siblings", uiWhite);
            modal.summaryPillarHubButton = CreateUIButton("SumHubBtn", sumPanel.transform, new Vector2(175, -95), new Vector2(155, 42), "Pillar Hub", uiWhite);
            modal.summaryVictoryLapButton = CreateUIButton("SumVictoryLapBtn", sumPanel.transform, new Vector2(0, -152), new Vector2(300, 42), "Ascend Victory Lap (Loop+)", uiWhite);
            modal.runSummaryPanel = sumPanel;

            // Controls & Field Guide Modal (F1)
            GameObject guidePanel = CreateModalBackdrop("FieldGuidePanel", canvasObj.transform, uiWhite, new Vector2(740, 520));
            CreateTMP("GuideHeader", guidePanel.transform, new Vector2(0, 224), new Vector2(620, 36), "COSMIC MYTHOS — FIELD GUIDE (F1)", 24, TextAlignmentOptions.Center);
            modal.guideBodyText = CreateTMP("GuideBody", guidePanel.transform, new Vector2(0, 15), new Vector2(680, 370),
                "<b>CONTROLS</b>\n" +
                "• WASD: Move   |   Arrows / Mouse: Shoot   |   Space: Dash (Agility i-frames)\n" +
                "• Q / E (L1 / R1): Cycle Hymn Deck (Hold: Jump to First / Last card)\n" +
                "• F: Interact (Chests, Altars, Vault, Forge, Portals)   |   G: Plant Shatter Spark (Bomb)\n" +
                "• R: Active Relic   |   Tab: Use Held Echo / Unidentified Capsule   |   M: Expand Map\n" +
                "• Esc: Pause & Build Codex   |   Hold Backspace: Quick Restart\n\n" +
                "<b>SYSTEMS & SYNERGIES</b>\n" +
                "• <b>Hymns</b>: Attack cards granting Devotion to the 5 Siblings (3 Devotion awakens a Transformation).\n" +
                "• <b>Relics</b>: Passive modifiers, Familiars, Orbitals, and tear behaviors (stacks freely).\n" +
                "• <b>Soul Fire & Void Ash</b>: Secondary shields absorbed before Base Life; shattered Void Ash erupts in room novas.\n" +
                "• <b>Secrets, Crawlspaces & Trials</b>: Bomb cracked walls, tinted rocks, Shopkeeper husks, Wheel of Fate & Seraph Statues with [G]; dash/Mantle past Curse Room (C) thorns.\n" +
                "• <b>Floor 2+ Escalation</b>: Unlocks the Shop Cosmic Forge (+Upgrade/Purge), Boss Rush Gauntlets, Planetariums (* w/ 1-6 Pip Astral Dice), Even-Floor Arcades ($ w/ 5+ Dust), and Floor Curses!",
                15, TextAlignmentOptions.TopLeft);
            modal.guideCloseButton = CreateUIButton("CloseGuideBtn", guidePanel.transform, new Vector2(0, -218), new Vector2(180, 38), "Close (F1)", uiWhite);
            modal.guidePanel = guidePanel;

            // Run Manager
            GameObject runMgrObj = new GameObject("CosmicRunManager");
            CosmicRunManager runMgr = runMgrObj.AddComponent<CosmicRunManager>();
            runMgr.floorGenerator = floorGen;
            runMgr.playerObject = playerObj;
            runMgr.hudController = hud;
            runMgr.playableCharacters = playableCharacters;
            runMgr.selectedCharacter = defaultCharacter;
        }

        private static GameObject CreateModalBackdrop(string name, Transform parent, Sprite uiWhite, Vector2 size)
        {
            GameObject panel = CreateUIRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Image bg = panel.AddComponent<Image>();
            bg.sprite = uiWhite;
            bg.color = new Color(0.05f, 0.06f, 0.14f, 0.95f);
            return panel;
        }

        private static Button CreateUIButton(string name, Transform parent, Vector2 pos, Vector2 size, string label, Sprite uiWhite)
        {
            GameObject btnObj = CreateUIRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            Image img = btnObj.AddComponent<Image>();
            img.sprite = uiWhite;
            img.color = new Color(0.16f, 0.22f, 0.38f, 1f);
            Button btn = btnObj.AddComponent<Button>();
            CreateTMP("Text", btnObj.transform, Vector2.zero, size - new Vector2(12, 8), label, 15, TextAlignmentOptions.Center);
            return btn;
        }

        private static GameObject BuildDraftCardChoicePrefab(Sprite uiWhite, Sprite uiCardFrame = null)
        {
            GameObject card = new GameObject("DraftCardChoice", typeof(RectTransform), typeof(Image));
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(205, 240);
            Image cardBg = card.GetComponent<Image>();
            cardBg.sprite = uiCardFrame != null ? uiCardFrame : uiWhite;
            cardBg.color = uiCardFrame != null ? Color.white : new Color(0.11f, 0.14f, 0.26f, 1f);

            GameObject art = CreateUIRect("CardArt", card.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 56), new Vector2(72, 72));
            art.AddComponent<Image>();
            CreateTMP("TitleText", card.transform, new Vector2(0, -4), new Vector2(190, 28), "Hymn", 16, TextAlignmentOptions.Center);
            CreateTMP("MultiplierText", card.transform, new Vector2(0, -34), new Vector2(190, 24), "Power: x1.0", 13, TextAlignmentOptions.Center);
            CreateTMP("DevotionText", card.transform, new Vector2(0, -58), new Vector2(190, 24), "+1 Death", 12, TextAlignmentOptions.Center);

            Button btn = CreateUIButton("SelectButton", card.transform, new Vector2(0, -94), new Vector2(150, 32), "Draft Hymn", uiWhite);
            btn.name = "SelectButton";
            return SaveAsPrefab(card, PrefabFolder + "/UI_DraftCardChoice.prefab");
        }

        private static GameObject BuildForgeSlotPrefab(Sprite uiWhite)
        {
            GameObject row = new GameObject("ForgeSlot", typeof(RectTransform), typeof(Image));
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(560, 48);
            row.GetComponent<Image>().sprite = uiWhite;
            row.GetComponent<Image>().color = new Color(0.11f, 0.14f, 0.24f, 1f);

            CreateTMP("TitleText", row.transform, new Vector2(-130, 0), new Vector2(270, 36), "Hymn (x1.0)", 15, TextAlignmentOptions.Left);
            Button upg = CreateUIButton("UpgradeButton", row.transform, new Vector2(85, 0), new Vector2(110, 32), "Upgrade", uiWhite);
            upg.name = "UpgradeButton";
            Button prg = CreateUIButton("PurgeButton", row.transform, new Vector2(205, 0), new Vector2(110, 32), "Purge", uiWhite);
            prg.name = "PurgeButton";
            return SaveAsPrefab(row, PrefabFolder + "/UI_ForgeSlot.prefab");
        }

        private static GameObject BuildHymnCardSlotUIPrefab(Sprite uiWhite, Sprite uiCardFrame = null)
        {
            GameObject root = new GameObject("HymnCardSlotUI", typeof(RectTransform), typeof(Image));
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(90, 128);
            Image slotBg = root.GetComponent<Image>();
            slotBg.sprite = uiCardFrame != null ? uiCardFrame : uiWhite;
            slotBg.color = uiCardFrame != null ? Color.white : new Color(0.1f, 0.12f, 0.22f, 0.95f);

            GameObject frame = CreateUIRect("ActiveFrame", root.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(8, 8));
            Image frameImg = frame.AddComponent<Image>();
            frameImg.sprite = uiWhite;
            frameImg.color = new Color(0.3f, 0.95f, 1f, 0.45f);

            GameObject art = CreateUIRect("CardIcon", root.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(56, 56));
            art.AddComponent<Image>();

            CreateTMP("TitleText", root.transform, new Vector2(0, -34), new Vector2(84, 24), "Hymn", 11, TextAlignmentOptions.Center);
            CreateTMP("ChargeText", root.transform, new Vector2(0, -52), new Vector2(84, 18), "3/3", 11, TextAlignmentOptions.Center);

            return SaveAsPrefab(root, PrefabFolder + "/UI_HymnCardSlot.prefab");
        }

        private static GameObject BuildMinimapTilePrefab(Sprite uiWhite)
        {
            GameObject tile = new GameObject("MinimapTile", typeof(RectTransform), typeof(Image));
            tile.GetComponent<RectTransform>().sizeDelta = new Vector2(17, 17);
            tile.GetComponent<Image>().sprite = uiWhite;

            TextMeshProUGUI txt = CreateTMP("Label", tile.transform, Vector2.zero, new Vector2(16, 16), "", 8, TextAlignmentOptions.Center);
            txt.color = Color.black;

            return SaveAsPrefab(tile, PrefabFolder + "/UI_MinimapTile.prefab");
        }

        private static Slider CreateBarSlider(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color fillColor, Sprite whiteSprite)
        {
            GameObject root = CreateUIRect(name, parent, anchor, anchor, pos, size);
            Image bg = root.AddComponent<Image>();
            bg.sprite = whiteSprite;
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

            GameObject fillArea = CreateUIRect("Fill Area", root.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-4, -4));
            GameObject fill = CreateUIRect("Fill", fillArea.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image fillImg = fill.AddComponent<Image>();
            fillImg.sprite = whiteSprite;
            fillImg.color = fillColor;

            Slider slider = root.AddComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.targetGraphic = fillImg;
            return slider;
        }

        private static GameObject CreateUIRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return go;
        }

        private static TextMeshProUGUI CreateTMP(string name, Transform parent, Vector2 pos, Vector2 size, string text, float fontSize, TextAlignmentOptions align, Vector2? anchor = null)
        {
            Vector2 a = anchor ?? new Vector2(0.5f, 0.5f);
            GameObject go = CreateUIRect(name, parent, a, a, pos, size);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = Color.white;
            return tmp;
        }

        private static GameObject BuildStarNodePrefab(Sprite sprite, Material beamMat)
        {
            GameObject go = new GameObject("StarNode");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1000;
            go.AddComponent<TopDownYSort>();

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.6f;

            StarNodeTether2D tether = go.AddComponent<StarNodeTether2D>();
            tether.constellationBeamMaterial = beamMat;
            return SaveAsPrefab(go, PrefabFolder + "/StarNode.prefab");
        }

        private static GameObject BuildPlayerProjectilePrefab(Sprite sprite, GameObject starNodePrefab)
        {
            GameObject go = new GameObject("WeepingStar_Projectile");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1500;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.25f;

            CosmicProjectile2D proj = go.AddComponent<CosmicProjectile2D>();
            proj.starNodePrefab = starNodePrefab;
            return SaveAsPrefab(go, PrefabFolder + "/WeepingStar_Projectile.prefab");
        }

        private static GameObject BuildEnemyProjectilePrefab(Sprite sprite)
        {
            GameObject go = new GameObject("Enemy_EmberProjectile");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1490;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            go.AddComponent<EnemyProjectile2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Enemy_EmberProjectile.prefab");
        }

        private static GameObject BuildEnemyPrefab(
            string name,
            Sprite sprite,
            CosmicEnemyAI2D.EnemyArchetype archetype,
            bool isMiniboss,
            float maxHp,
            GameObject enemyProj,
            GameObject draftChest,
            GameObject dustDrop,
            GameObject keyDrop,
            GameObject sparkDrop,
            GameObject soulFireDrop,
            GameObject heartDrop,
            Color? overrideTint = null,
            GameObject capsuleDrop = null)
        {
            GameObject go = new GameObject(name);
            go.tag = "Enemy";

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            if (overrideTint.HasValue) sr.color = overrideTint.Value;
            sr.sortingOrder = 1000;
            go.AddComponent<TopDownYSort>();

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = isMiniboss ? 0.65f : 0.45f;

            CosmicHealth hp = go.AddComponent<CosmicHealth>();
            hp.maxHealth = maxHp;
            hp.targetSpriteRenderer = sr;

            CosmicEnemyAI2D ai = go.AddComponent<CosmicEnemyAI2D>();
            ai.archetype = archetype;
            ai.isMiniboss = isMiniboss;
            ai.enemyProjectilePrefab = enemyProj;
            ai.hymnDraftChestPrefab = draftChest;
            if (isMiniboss)
            {
                go.transform.localScale = Vector3.one * 1.35f;
                ai.radialOrFanCount = 7;
            }

            EnemyLootDropper2D loot = go.AddComponent<EnemyLootDropper2D>();
            loot.cosmicDustPickupPrefab = dustDrop;
            loot.astralKeyPickupPrefab = keyDrop;
            loot.shatterSparkPickupPrefab = sparkDrop;
            loot.soulFirePickupPrefab = soulFireDrop;
            loot.heartPickupPrefab = heartDrop;
            loot.capsulePickupPrefab = capsuleDrop;

            go.AddComponent<EnemyHealthBar2D>();

            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildBossRushAltarPrefab(Sprite altarSprite, List<GameObject> bossRushEnemies, GameObject relicPedestal, GameObject voidAshDrop)
        {
            GameObject go = new GameObject("Altar_BossRushGauntlet");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.color = Color.white;
            sr.sortingOrder = 910;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            BossRushAltar2D rush = go.AddComponent<BossRushAltar2D>();
            rush.bossRushEnemyPrefabs = new List<GameObject>(bossRushEnemies);
            rush.relicPedestalPrefab = relicPedestal;
            rush.voidAshPrefab = voidAshDrop;
            CreateWorldLabel(go.transform, "RushLabel", new Vector3(0f, 1.0f, 0f), 1.95f, new Color(1f, 0.45f, 0.52f)).text = "Boss Rush [F]\n(3 Waves -> Choice Relics)";
            return SaveAsPrefab(go, PrefabFolder + "/Altar_BossRushGauntlet.prefab");
        }

        private static GameObject BuildBossSolarisPrefab(
            Sprite sprite,
            GameObject enemyProj,
            GameObject draftChest,
            GameObject relicPedestal,
            GameObject portal,
            GameObject godShrineDeal,
            GameObject bossRushAltar = null,
            GameObject starNode = null)
        {
            GameObject go = new GameObject("Boss_Solaris");
            go.tag = "Enemy";

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1000;
            go.AddComponent<TopDownYSort>();

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.9f;

            CosmicHealth hp = go.AddComponent<CosmicHealth>();
            hp.maxHealth = 900f;
            hp.targetSpriteRenderer = sr;

            SolarisBossAI2D bossAI = go.AddComponent<SolarisBossAI2D>();
            bossAI.enemyProjectilePrefab = enemyProj;
            bossAI.starNodePrefab = starNode;

            FloorBossPortal2D bossPortal = go.AddComponent<FloorBossPortal2D>();
            bossPortal.hymnDraftChestPrefab = draftChest;
            bossPortal.bossRelicPedestalPrefab = relicPedestal;
            bossPortal.ascensionPortalPrefab = portal;
            bossPortal.godShrineDealPrefab = godShrineDeal;
            bossPortal.bossRushAltarPrefab = bossRushAltar;

            return SaveAsPrefab(go, PrefabFolder + "/Boss_Solaris.prefab");
        }

        private static GameObject BuildGodAspectBossPrefab(
            string prefabName,
            string displayName,
            GodAspect aspect,
            Sprite sprite,
            Color tint,
            GameObject enemyProj,
            GameObject summonMinion,
            GameObject draftChest,
            GameObject relicPedestal,
            GameObject portal,
            GameObject godShrineDeal,
            GameObject bossRushAltar = null)
        {
            GameObject go = new GameObject(prefabName);
            go.tag = "Enemy";

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = 1000;
            go.AddComponent<TopDownYSort>();

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.9f;

            CosmicHealth hp = go.AddComponent<CosmicHealth>();
            hp.maxHealth = 820f;
            hp.targetSpriteRenderer = sr;

            GodAspectBossAI2D bossAI = go.AddComponent<GodAspectBossAI2D>();
            bossAI.bossDisplayName = displayName;
            bossAI.godAspect = aspect;
            bossAI.enemyProjectilePrefab = enemyProj;
            bossAI.summonMinionPrefab = summonMinion;

            FloorBossPortal2D bossPortal = go.AddComponent<FloorBossPortal2D>();
            bossPortal.hymnDraftChestPrefab = draftChest;
            bossPortal.bossRelicPedestalPrefab = relicPedestal;
            bossPortal.ascensionPortalPrefab = portal;
            bossPortal.godShrineDealPrefab = godShrineDeal;
            bossPortal.bossRushAltarPrefab = bossRushAltar;

            return SaveAsPrefab(go, $"{PrefabFolder}/{prefabName}.prefab");
        }

        private static GameObject BuildIslandPrefab(
            string name,
            Sprite islandSprite,
            Sprite barrierSprite,
            Sprite rockSprite,
            RoomType type,
            GameObject[] enemies,
            GameObject lavaPrefab,
            GameObject rockPrefab,
            GameObject centerFeaturePrefab,
            System.Action<GameObject> postCustomize = null)
        {
            GameObject root = new GameObject(name);
            SpriteRenderer floorSr = root.AddComponent<SpriteRenderer>();
            floorSr.sprite = islandSprite;
            floorSr.sortingOrder = -500;
            root.transform.localScale = new Vector3(1.8f, 1.8f, 1f);

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(6.8f, 4.8f);

            IslandCombatController2D combat = root.AddComponent<IslandCombatController2D>();
            combat.roomType = type;
            combat.enemyPrefabs = enemies ?? new GameObject[0];

            RoomDoorways2D doorways = root.AddComponent<RoomDoorways2D>();

            // Permanent corner perimeter walls (keeps player & tears inside room except at N/S/E/W doorways)
            CreatePerimeterWallSegment(root.transform, "Wall_TL", new Vector2(-2.35f, 2.85f), new Vector2(3.3f, 0.35f));
            CreatePerimeterWallSegment(root.transform, "Wall_TR", new Vector2(2.35f, 2.85f), new Vector2(3.3f, 0.35f));
            CreatePerimeterWallSegment(root.transform, "Wall_BL", new Vector2(-2.35f, -2.85f), new Vector2(3.3f, 0.35f));
            CreatePerimeterWallSegment(root.transform, "Wall_BR", new Vector2(2.35f, -2.85f), new Vector2(3.3f, 0.35f));
            CreatePerimeterWallSegment(root.transform, "Wall_LT", new Vector2(-3.85f, 1.75f), new Vector2(0.35f, 2.2f));
            CreatePerimeterWallSegment(root.transform, "Wall_LB", new Vector2(-3.85f, -1.75f), new Vector2(0.35f, 2.2f));
            CreatePerimeterWallSegment(root.transform, "Wall_RT", new Vector2(3.85f, 1.75f), new Vector2(0.35f, 2.2f));
            CreatePerimeterWallSegment(root.transform, "Wall_RB", new Vector2(3.85f, -1.75f), new Vector2(0.35f, 2.2f));

            // 4 Cardinal Doorway Edges (N, S, E, W)
            doorways.north = CreateCardinalEdge(root.transform, "North", new Vector3(0f, 2.85f, 0f), new Vector2(1.4f, 0.4f), barrierSprite, rockSprite);
            doorways.south = CreateCardinalEdge(root.transform, "South", new Vector3(0f, -2.85f, 0f), new Vector2(1.4f, 0.4f), barrierSprite, rockSprite);
            doorways.east = CreateCardinalEdge(root.transform, "East", new Vector3(3.85f, 0f, 0f), new Vector2(0.4f, 1.3f), barrierSprite, rockSprite);
            doorways.west = CreateCardinalEdge(root.transform, "West", new Vector3(-3.85f, 0f, 0f), new Vector2(0.4f, 1.3f), barrierSprite, rockSprite);

            combat.pillarBarriers = new[]
            {
                doorways.north.combatBarrier,
                doorways.south.combatBarrier,
                doorways.east.combatBarrier,
                doorways.west.combatBarrier
            };

            if (enemies != null && enemies.Length > 0)
            {
                Vector3[] spawns =
                {
                    new Vector3(-2.1f, 1.3f, 0f),
                    new Vector3(2.1f, 1.3f, 0f),
                    new Vector3(2.1f, -1.3f, 0f),
                    new Vector3(-2.1f, -1.3f, 0f)
                };
                int count = (type == RoomType.Boss || type == RoomType.Miniboss) ? 1 : spawns.Length;
                combat.spawnPoints = new Transform[count];
                for (int i = 0; i < count; i++)
                {
                    GameObject sp = new GameObject($"SpawnPoint_{i}");
                    sp.transform.SetParent(root.transform, false);
                    sp.transform.localPosition = (type == RoomType.Boss || type == RoomType.Miniboss) ? Vector3.zero : spawns[i];
                    combat.spawnPoints[i] = sp.transform;
                }
            }

            if (rockPrefab != null)
            {
                Vector3[] rockOffsets =
                {
                    new Vector3(-1.3f, 0.9f, 0f),
                    new Vector3(1.3f, 0.9f, 0f),
                    new Vector3(1.3f, -0.9f, 0f),
                    new Vector3(-1.3f, -0.9f, 0f)
                };
                for (int i = 0; i < rockOffsets.Length; i++)
                {
                    GameObject rk = Object.Instantiate(rockPrefab, root.transform);
                    rk.transform.localPosition = rockOffsets[i];
                }
            }

            if (lavaPrefab != null)
            {
                GameObject lava = Object.Instantiate(lavaPrefab, root.transform);
                lava.transform.localPosition = new Vector3(-2.2f, 0.35f, 0f);
            }

            if (centerFeaturePrefab != null)
            {
                if (type == RoomType.Standard)
                {
                    combat.clearRewardPrefab = centerFeaturePrefab;
                }
                else
                {
                    GameObject feature = Object.Instantiate(centerFeaturePrefab, root.transform);
                    feature.transform.localPosition = Vector3.zero;
                }
            }

            postCustomize?.Invoke(root);
            return SaveAsPrefab(root, $"{PrefabFolder}/{name}.prefab");
        }

        private static void CreatePerimeterWallSegment(Transform parent, string wallName, Vector2 localPos, Vector2 size)
        {
            GameObject wall = new GameObject(wallName);
            wall.tag = "Environment";
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = localPos;
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = size;
        }

        private static RoomDoorways2D.CardinalEdge CreateCardinalEdge(
            Transform parent,
            string dirName,
            Vector3 localPos,
            Vector2 colliderSize,
            Sprite barrierSprite,
            Sprite rockSprite)
        {
            var edge = new RoomDoorways2D.CardinalEdge();

            GameObject solid = new GameObject($"SolidWall_{dirName}");
            solid.tag = "Environment";
            solid.transform.SetParent(parent, false);
            solid.transform.localPosition = localPos;
            BoxCollider2D solidCol = solid.AddComponent<BoxCollider2D>();
            solidCol.size = colliderSize;
            SpriteRenderer solidSr = solid.AddComponent<SpriteRenderer>();
            solidSr.sprite = rockSprite;
            solidSr.color = new Color(0.25f, 0.22f, 0.34f, 0.9f);
            solidSr.sortingOrder = 450;
            edge.solidWall = solid;

            GameObject bar = new GameObject($"PillarBarrier_{dirName}");
            bar.transform.SetParent(parent, false);
            bar.transform.localPosition = localPos;
            SpriteRenderer bsr = bar.AddComponent<SpriteRenderer>();
            bsr.sprite = barrierSprite;
            bsr.sortingOrder = 500;
            BoxCollider2D bcol = bar.AddComponent<BoxCollider2D>();
            bcol.size = colliderSize;
            edge.combatBarrier = bar;

            GameObject secObj = new GameObject($"SecretWall_{dirName}");
            secObj.tag = "Environment";
            secObj.transform.SetParent(parent, false);
            secObj.transform.localPosition = localPos;
            SpriteRenderer ssr = secObj.AddComponent<SpriteRenderer>();
            ssr.sprite = rockSprite;
            ssr.color = new Color(0.45f, 0.42f, 0.58f, 1f);
            ssr.sortingOrder = 460;
            BoxCollider2D scol = secObj.AddComponent<BoxCollider2D>();
            scol.size = colliderSize;
            edge.secretWall = secObj.AddComponent<SecretWallBarrier2D>();
            secObj.SetActive(false);

            GameObject keyObj = new GameObject($"KeyDoor_{dirName}");
            keyObj.transform.SetParent(parent, false);
            keyObj.transform.localPosition = localPos;
            SpriteRenderer ksr = keyObj.AddComponent<SpriteRenderer>();
            ksr.sprite = barrierSprite;
            ksr.color = new Color(1f, 0.82f, 0.22f, 1f);
            ksr.sortingOrder = 510;
            BoxCollider2D kcol = keyObj.AddComponent<BoxCollider2D>();
            kcol.size = colliderSize;
            edge.keyLockDoor = keyObj.AddComponent<KeyLockedDoor2D>();
            keyObj.SetActive(false);

            GameObject curseObj = new GameObject($"CurseThornDoor_{dirName}");
            curseObj.transform.SetParent(parent, false);
            curseObj.transform.localPosition = localPos;
            SpriteRenderer csr = curseObj.AddComponent<SpriteRenderer>();
            csr.sprite = barrierSprite;
            csr.color = new Color(0.95f, 0.14f, 0.28f, 0.72f);
            csr.sortingOrder = 505;
            BoxCollider2D ccol = curseObj.AddComponent<BoxCollider2D>();
            ccol.isTrigger = true;
            ccol.size = colliderSize;
            curseObj.AddComponent<CurseThornThreshold2D>();
            edge.curseThornDoor = curseObj;
            curseObj.SetActive(false);

            return edge;
        }

        private static GameObject BuildShopIslandPrefab(Sprite islandSprite, Sprite barrierSprite, Sprite rockSprite, Sprite altarSprite, GameObject dustDrop, GameObject effigyPrefab, GameObject relicPedestalPrefab, GameObject greedBossPrefab, EmotionItemData steamSaleRelic, List<EmotionItemData> relics, List<ActiveRelicData> activeRelics, List<PixieData> pixies, List<EchoConsumableData> echoes)
        {
            return BuildIslandPrefab("Island_Shop", islandSprite, barrierSprite, rockSprite, RoomType.Shop, null, null, null, null, instance =>
            {
                ShopGreedAmbush2D greed = instance.AddComponent<ShopGreedAmbush2D>();
                greed.greedMinibossPrefab = greedBossPrefab;
                greed.dustPickupPrefab = dustDrop;
                greed.relicPedestalPrefab = relicPedestalPrefab;
                greed.steamSaleRelic = steamSaleRelic;

                if (effigyPrefab != null)
                {
                    GameObject effigy = Object.Instantiate(effigyPrefab, instance.transform);
                    effigy.transform.localPosition = new Vector3(0f, 1.9f, 0f);
                }
                instance.AddComponent<ShopForgeController>();
                BoxCollider2D forgeCol = instance.AddComponent<BoxCollider2D>();
                forgeCol.isTrigger = true;
                forgeCol.size = new Vector2(1.8f, 1.8f);
                CreateWorldLabel(instance.transform, "ForgeLabel", new Vector3(0f, -1.2f, 0f), 2.1f, new Color(0.6f, 0.9f, 1f)).text = "Cosmic Forge [F]\n(Floor 2+)";

                GameObject rerollObj = new GameObject("ShopRerollAltar");
                rerollObj.transform.SetParent(instance.transform, false);
                rerollObj.transform.localPosition = new Vector3(-2.3f, -1.1f, 0f);
                CircleCollider2D rerollCol = rerollObj.AddComponent<CircleCollider2D>();
                rerollCol.isTrigger = true;
                rerollCol.radius = 0.7f;
                ShopRerollAltar2D reroll = rerollObj.AddComponent<ShopRerollAltar2D>();
                reroll.worldLabel = CreateWorldLabel(rerollObj.transform, "RerollLabel", new Vector3(0f, 0.7f, 0f), 2.1f, new Color(1f, 0.85f, 0.4f));

                GameObject vaultObj = new GameObject("ShopDonationVault");
                vaultObj.transform.SetParent(instance.transform, false);
                vaultObj.transform.localPosition = new Vector3(2.3f, -1.1f, 0f);
                SpriteRenderer vaultSr = vaultObj.AddComponent<SpriteRenderer>();
                vaultSr.sprite = altarSprite;
                vaultSr.color = new Color(0.45f, 0.88f, 1f);
                vaultSr.sortingOrder = 900;
                vaultObj.transform.localScale = Vector3.one * 0.8f;
                CircleCollider2D vaultCol = vaultObj.AddComponent<CircleCollider2D>();
                vaultCol.isTrigger = true;
                vaultCol.radius = 0.75f;
                ShopDonationBox2D vault = vaultObj.AddComponent<ShopDonationBox2D>();
                vault.dustPickupPrefab = dustDrop;
                vault.worldStatusLabel = CreateWorldLabel(vaultObj.transform, "VaultLabel", new Vector3(0f, 0.85f, 0f), 2.0f, new Color(0.55f, 0.92f, 1f));

                var types = new[]
                {
                    ShopPedestalVending2D.MerchandiseType.Relic,
                    ShopPedestalVending2D.MerchandiseType.RandomAny,
                    ShopPedestalVending2D.MerchandiseType.EchoConsumable,
                    ShopPedestalVending2D.MerchandiseType.SoulFire
                };
                for (int i = 0; i < types.Length; i++)
                {
                    GameObject ped = new GameObject($"ShopPedestal_{i}");
                    ped.transform.SetParent(instance.transform, false);
                    ped.transform.localPosition = new Vector3((i - 1.5f) * 1.2f, 0.55f, 0f);
                    CircleCollider2D col = ped.AddComponent<CircleCollider2D>();
                    col.isTrigger = true;
                    col.radius = 0.7f;

                    ShopPedestalVending2D vend = ped.AddComponent<ShopPedestalVending2D>();
                    vend.merchandiseType = types[i];
                    vend.relicPool = new List<EmotionItemData>(relics);
                    vend.activeRelicPool = new List<ActiveRelicData>(activeRelics);
                    vend.pixiePool = new List<PixieData>(pixies);
                    vend.echoPool = new List<EchoConsumableData>(echoes);

                    GameObject anchor = new GameObject("DisplayAnchor");
                    anchor.transform.SetParent(ped.transform, false);
                    anchor.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                    SpriteRenderer iconSr = anchor.AddComponent<SpriteRenderer>();
                    iconSr.sortingOrder = 920;
                    vend.displayAnchor = anchor.transform;
                    vend.displayIconRenderer = iconSr;

                    vend.worldNameText = CreateWorldLabel(ped.transform, "NameTag", new Vector3(0f, 0.85f, 0f), 2.4f, Color.white);
                    vend.worldPriceText = CreateWorldLabel(ped.transform, "PriceTag", new Vector3(0f, -0.55f, 0f), 2.2f, new Color(1f, 0.85f, 0.25f));
                }
            });
        }

        private static TextMeshPro CreateWorldLabel(Transform parent, string name, Vector3 localPos, float fontSize, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.sortingOrder = 1500;
            return tmp;
        }

        private static GameObject BuildStandardVariant(
            string name,
            Sprite islandSprite,
            Sprite barrierSprite,
            Sprite rockSprite,
            GameObject[] enemies,
            GameObject lavaPrefab,
            GameObject rockPrefab,
            GameObject tintedRockPrefab,
            GameObject crystalPrefab,
            GameObject rewardDrop,
            bool doubleLava,
            bool centerTintedRock,
            System.Action<GameObject> extraCustomize = null)
        {
            return BuildIslandPrefab(name, islandSprite, barrierSprite, rockSprite, RoomType.Standard, enemies, lavaPrefab, rockPrefab, rewardDrop, root =>
            {
                if (doubleLava && lavaPrefab != null)
                {
                    GameObject lava2 = Object.Instantiate(lavaPrefab, root.transform);
                    lava2.transform.localPosition = new Vector3(2.2f, -0.35f, 0f);
                }
                if (centerTintedRock && tintedRockPrefab != null)
                {
                    GameObject tinted = Object.Instantiate(tintedRockPrefab, root.transform);
                    tinted.transform.localPosition = new Vector3(0f, 0.2f, 0f);
                }
                if (crystalPrefab != null)
                {
                    GameObject c1 = Object.Instantiate(crystalPrefab, root.transform);
                    c1.transform.localPosition = new Vector3(-2.6f, -1.75f, 0f);
                    GameObject c2 = Object.Instantiate(crystalPrefab, root.transform);
                    c2.transform.localPosition = new Vector3(2.6f, 1.75f, 0f);
                }
                extraCustomize?.Invoke(root);
            });
        }

        private static GameObject BuildSplitterEnemyPrefab(
            string name,
            Sprite sprite,
            GameObject splitChildPrefab,
            GameObject enemyProj,
            GameObject dustDrop,
            GameObject keyDrop,
            GameObject sparkDrop,
            GameObject soulFireDrop,
            GameObject heartDrop)
        {
            GameObject prefab = BuildEnemyPrefab(name, sprite, CosmicEnemyAI2D.EnemyArchetype.VoidChaser, false, 95f, enemyProj, null, dustDrop, keyDrop, sparkDrop, soulFireDrop, heartDrop);
            GameObject instance = Object.Instantiate(prefab);
            instance.name = name;
            instance.transform.localScale = Vector3.one * 1.25f;
            SplittingEnemy2D split = instance.AddComponent<SplittingEnemy2D>();
            split.splitChildPrefab = splitChildPrefab;
            split.remainingSplits = 1;
            GameObject saved = SaveAsPrefab(instance, $"{PrefabFolder}/{name}.prefab");
            return saved;
        }

        private static SiblingCharacterData CreateSiblingAsset(
            string assetName,
            string displayName,
            GodAspect aspect,
            string tagline,
            Sprite charSprite,
            Color tint,
            float maxHp,
            float soulFire,
            float power,
            float cadence,
            float velocity,
            float reach,
            float moveSpeed,
            float agility,
            int bonusCharges,
            HymnAttackData starterHymn,
            HymnAttackData extraHymn,
            EmotionItemData relic,
            PixieData pixie,
            ActiveRelicData activeRelic,
            EchoConsumableData echo)
        {
            var data = CreateOrReplaceAsset<SiblingCharacterData>($"{DataFolder}/{assetName}.asset");
            data.siblingName = displayName;
            data.aspect = aspect;
            data.loreTagline = tagline;
            data.characterSprite = charSprite;
            data.characterTint = tint;
            data.startingMaxHealth = maxHp;
            data.startingSoulFire = soulFire;
            data.basePower = power;
            data.baseCadence = cadence;
            data.baseVelocity = velocity;
            data.baseReach = reach;
            data.baseMoveSpeed = moveSpeed;
            data.baseAgility = agility;
            data.baseBonusCharges = bonusCharges;
            data.starterHymn = starterHymn;
            data.extraStartingHymns = extraHymn != null ? new List<HymnAttackData> { extraHymn } : new List<HymnAttackData>();
            data.startingRelics = relic != null ? new List<EmotionItemData> { relic } : new List<EmotionItemData>();
            data.startingPixie = pixie;
            data.startingActiveRelic = activeRelic;
            data.startingEcho = echo;
            EditorUtility.SetDirty(data);
            return data;
        }

        private static GameObject BuildLightBridgePrefab(Sprite sprite)
        {
            GameObject go = new GameObject("LightBridge");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = -400;
            go.transform.localScale = new Vector3(1.6f, 6.0f, 1f);

            // Side rails keep the player cleanly on the bridge between rooms without protruding inside rooms
            CreatePerimeterWallSegment(go.transform, "BridgeRail_Left", new Vector2(-0.85f, 0f), new Vector2(0.18f, 1.2f));
            CreatePerimeterWallSegment(go.transform, "BridgeRail_Right", new Vector2(0.85f, 0f), new Vector2(0.18f, 1.2f));

            return SaveAsPrefab(go, PrefabFolder + "/LightBridge.prefab");
        }

        private static GameObject BuildSimpleSpritePrefab(string name, Sprite sprite, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildCurrencyPickupPrefab(string name, Sprite sprite, CurrencyWorldPickup2D.CurrencyKind kind, int amount, Color? tint = null)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            if (tint.HasValue) sr.color = tint.Value;
            sr.sortingOrder = 800;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            CurrencyWorldPickup2D p = go.AddComponent<CurrencyWorldPickup2D>();
            p.kind = kind;
            p.amount = amount;
            go.AddComponent<WorldPickupBob2D>().magnetizeToPlayer = true;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildSoulFirePickupPrefab(string name, Sprite sprite, float amount)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 800;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            SoulFirePickup2D p = go.AddComponent<SoulFirePickup2D>();
            p.soulFireAmount = amount;
            go.AddComponent<WorldPickupBob2D>().magnetizeToPlayer = true;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildVoidAshPickupPrefab(string name, Sprite sprite, float amount)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 805;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            VoidAshPickup2D p = go.AddComponent<VoidAshPickup2D>();
            p.voidAshAmount = amount;
            go.AddComponent<WorldPickupBob2D>().magnetizeToPlayer = true;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildBatteryPickupPrefab(string name, Sprite sprite, float chargeAmt, bool full)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 805;
            go.transform.localScale = Vector3.one * 0.95f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            AstralBatteryPickup2D p = go.AddComponent<AstralBatteryPickup2D>();
            p.chargeAmount = chargeAmt;
            p.fullRecharge = full;
            go.AddComponent<WorldPickupBob2D>().magnetizeToPlayer = true;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildShopkeeperEffigyPrefab(Sprite sprite, List<GameObject> lootDrops, GameObject dustDrop, GameObject voidAshDrop)
        {
            GameObject go = new GameObject("Prop_ShopkeeperEffigy");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 890;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            ShopkeeperEffigy2D effigy = go.AddComponent<ShopkeeperEffigy2D>();
            effigy.lootDropPrefabs = new List<GameObject>(lootDrops);
            effigy.guaranteedDustPrefab = dustDrop;
            effigy.voidAshPrefab = voidAshDrop;
            CreateWorldLabel(go.transform, "EffigyLabel", new Vector3(0f, 0.9f, 0f), 1.85f, new Color(0.75f, 0.72f, 0.85f)).text = "Stone Husk\n(Bomb [G])";
            return SaveAsPrefab(go, $"{PrefabFolder}/Prop_ShopkeeperEffigy.prefab");
        }

        private static GameObject BuildEchoPickupPrefab(string name, Sprite sprite, EchoConsumableData defaultEcho)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 800;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            EchoWorldPickup2D p = go.AddComponent<EchoWorldPickup2D>();
            p.echoData = defaultEcho;
            go.AddComponent<WorldPickupBob2D>();
            GameObject saved = SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
            saved.GetComponent<EchoWorldPickup2D>().selfPrefabReference = saved;
            EditorUtility.SetDirty(saved);
            return saved;
        }

        private static GameObject BuildCapsulePickupPrefab(string name, Sprite sprite)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 805;
            go.transform.localScale = new Vector3(0.75f, 1.1f, 1f);
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            go.AddComponent<CapsuleWorldPickup2D>();
            go.AddComponent<WorldPickupBob2D>();
            GameObject saved = SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
            saved.GetComponent<CapsuleWorldPickup2D>().selfPrefabReference = saved;
            EditorUtility.SetDirty(saved);
            return saved;
        }

        private static GameObject BuildPixiePickupPrefab(string name, Sprite sprite, PixieData defaultPixie)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 800;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            PixiePickup2D p = go.AddComponent<PixiePickup2D>();
            p.pixieData = defaultPixie;
            go.AddComponent<WorldPickupBob2D>();
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildActiveRelicPickupPrefab(string name, Sprite sprite, ActiveRelicData defaultRelic)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 800;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;
            ActiveRelicWorldPickup2D p = go.AddComponent<ActiveRelicWorldPickup2D>();
            p.relicData = defaultRelic;
            go.AddComponent<WorldPickupBob2D>();
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildCosmicChestPrefab(
            string name,
            Sprite sprite,
            Color tint,
            bool requiresKey,
            bool isSpiked,
            List<GameObject> pickupLootPool,
            GameObject optionalRelicPedestal)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = 880;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.75f;
            CosmicChest2D chest = go.AddComponent<CosmicChest2D>();
            chest.requiresAstralKey = requiresKey;
            chest.isSpikedChest = isSpiked;
            chest.pickupLootPool = new List<GameObject>(pickupLootPool);
            chest.optionalRelicPedestalPrefab = optionalRelicPedestal;
            go.AddComponent<WorldPickupBob2D>().bobAmplitude = 0.04f;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildCrimsonChestPrefab(
            Sprite sprite,
            List<GameObject> pickupLootPool,
            GameObject optionalRelicPedestal,
            GameObject voidAsh,
            GameObject soulFire,
            GameObject ambushEnemy)
        {
            GameObject go = new GameObject("Chest_Crimson");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 885;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.75f;
            CosmicChest2D chest = go.AddComponent<CosmicChest2D>();
            chest.requiresAstralKey = false;
            chest.isCrimsonChest = true;
            chest.pickupLootPool = new List<GameObject>(pickupLootPool);
            chest.optionalRelicPedestalPrefab = optionalRelicPedestal;
            chest.voidAshPrefab = voidAsh;
            chest.soulFirePrefab = soulFire;
            chest.enemyAmbushPrefab = ambushEnemy;
            go.AddComponent<WorldPickupBob2D>().bobAmplitude = 0.04f;
            return SaveAsPrefab(go, PrefabFolder + "/Chest_Crimson.prefab");
        }

        private static GameObject BuildRoomRewardDropperPrefab(
            GameObject dust,
            GameObject heart,
            GameObject soulFire,
            GameObject key,
            GameObject spark,
            GameObject goldenChest,
            GameObject freeChest,
            GameObject echoWorld,
            List<EchoConsumableData> echoes,
            GameObject pixieWorld,
            List<PixieData> pixies,
            GameObject voidAsh = null)
        {
            GameObject go = new GameObject("RoomReward_Table");
            RoomRewardDropper2D dropper = go.AddComponent<RoomRewardDropper2D>();
            dropper.rewardEntries = new List<RoomRewardDropper2D.WeightedPrefabEntry>
            {
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Cosmic Dust", prefab = dust, weight = 2.4f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Red Heart", prefab = heart, weight = 1.3f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Soul Fire", prefab = soulFire, weight = 0.85f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Void Ash", prefab = voidAsh, weight = 0.45f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Astral Key", prefab = key, weight = 0.7f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Shatter Spark", prefab = spark, weight = 0.8f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Golden Chest", prefab = goldenChest, weight = 0.45f },
                new RoomRewardDropper2D.WeightedPrefabEntry { label = "Cosmic Chest", prefab = freeChest, weight = 0.45f }
            };
            dropper.echoWorldPickupPrefab = echoWorld;
            dropper.echoPool = new List<EchoConsumableData>(echoes);
            dropper.pixieWorldPickupPrefab = pixieWorld;
            dropper.pixiePool = new List<PixieData>(pixies);
            return SaveAsPrefab(go, PrefabFolder + "/RoomReward_Table.prefab");
        }

        private static GameObject BuildHealthPickupPrefab(string name, Sprite sprite, float amount)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 800;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            HealthPickup2D p = go.AddComponent<HealthPickup2D>();
            p.healAmount = amount;
            go.AddComponent<WorldPickupBob2D>().magnetizeToPlayer = true;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildBreakableRockPrefab(
            string name,
            Sprite sprite,
            Color tint,
            bool isTinted,
            GameObject optionalLoot,
            GameObject guaranteedSoulFire,
            GameObject guaranteedKey)
        {
            GameObject go = new GameObject(name);
            go.tag = "Environment";
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = 500;
            go.AddComponent<TopDownYSort>().isStaticProp = true;
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.85f, 0.85f);
            BreakableRock2D rock = go.AddComponent<BreakableRock2D>();
            rock.isTintedRock = isTinted;
            rock.optionalLootDropPrefab = optionalLoot;
            rock.guaranteedSoulFirePrefab = guaranteedSoulFire;
            rock.guaranteedKeyPrefab = guaranteedKey;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildCrawlspacePrefab(Sprite portalSprite, GameObject relicPedestal, List<GameObject> bonusSupplies)
        {
            GameObject go = new GameObject("Crawlspace_StarlightRift");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = portalSprite;
            sr.sortingOrder = -50;
            go.transform.localScale = Vector3.one * 0.95f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.65f;
            AstralCrawlspace2D cs = go.AddComponent<AstralCrawlspace2D>();
            cs.relicPedestalPrefab = relicPedestal;
            cs.bonusSupplyPrefabs = new List<GameObject>(bonusSupplies);
            CreateWorldLabel(go.transform, "CrawlLabel", new Vector3(0f, 0.85f, 0f), 1.9f, new Color(0.55f, 0.95f, 1f)).text = "Starlight Rift [F]\n(Crawlspace)";
            return SaveAsPrefab(go, PrefabFolder + "/Crawlspace_StarlightRift.prefab");
        }

        private static GameObject BuildAstralDiceAltarPrefab(Sprite altarSprite, List<EmotionItemData> relics, List<ActiveRelicData> activeRelics, List<GameObject> pickups)
        {
            GameObject go = new GameObject("AstralDiceAltar");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.sortingOrder = 900;
            go.transform.localScale = Vector3.one * 0.85f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.75f;
            AstralDiceAltar2D dice = go.AddComponent<AstralDiceAltar2D>();
            dice.relicPool = new List<EmotionItemData>(relics);
            dice.activeRelicPool = new List<ActiveRelicData>(activeRelics);
            dice.pickupPool = new List<GameObject>(pickups);
            dice.worldLabel = CreateWorldLabel(go.transform, "DiceLabel", new Vector3(0f, 0.85f, 0f), 2.0f, new Color(0.55f, 0.95f, 1f));
            return SaveAsPrefab(go, PrefabFolder + "/AstralDiceAltar.prefab");
        }

        private static GameObject BuildBreakablePotPrefab(string name, Sprite sprite, GameObject dropPrefab)
        {
            GameObject go = new GameObject(name);
            go.tag = "Environment";
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 500;
            go.transform.localScale = Vector3.one * 1.15f;
            go.AddComponent<TopDownYSort>().isStaticProp = true;
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.55f, 0.55f);
            BreakablePot2D pot = go.AddComponent<BreakablePot2D>();
            pot.dropPrefab = dropPrefab;
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildAstralDecoyPrefab(Sprite playerSprite)
        {
            GameObject go = new GameObject("AstralDecoy");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = playerSprite;
            sr.color = new Color(0.85f, 0.58f, 1f, 0.85f);
            sr.sortingOrder = 950;
            go.AddComponent<TopDownYSort>();
            go.AddComponent<AstralDecoy2D>();
            return SaveAsPrefab(go, PrefabFolder + "/AstralDecoy.prefab");
        }

        private static GameObject BuildShatterSparkBombPrefab(Sprite sprite)
        {
            GameObject go = new GameObject("ShatterSpark_Bomb");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 900;
            go.AddComponent<ShatterSparkExplosive2D>();
            return SaveAsPrefab(go, PrefabFolder + "/ShatterSpark_Bomb.prefab");
        }

        private static GameObject BuildExplosiveOrbPrefab(Sprite sparkSprite)
        {
            GameObject go = new GameObject("ExplosiveOrb_Projectile");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sparkSprite;
            sr.color = new Color(1f, 0.55f, 0.25f, 1f);
            sr.sortingOrder = 1510;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.34f;
            go.AddComponent<ExplosiveOrbProjectile2D>();
            return SaveAsPrefab(go, PrefabFolder + "/ExplosiveOrb_Projectile.prefab");
        }

        private static GameObject BuildRelicPedestalPrefab(Sprite sprite, List<EmotionItemData> relicPool, bool requiresKey)
        {
            string name = requiresKey ? "Pedestal_Relic_Locked" : "Pedestal_Relic";
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 900;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.7f;
            RelicWorldPickup2D p = go.AddComponent<RelicWorldPickup2D>();
            p.randomRelicPool = new List<EmotionItemData>(relicPool);
            p.requiresAstralKey = requiresKey;
            p.iconRenderer = sr;
            p.worldLabel = CreateWorldLabel(go.transform, "RelicLabel", new Vector3(0f, 0.85f, 0f), 2.1f, new Color(0.85f, 0.95f, 1f));
            go.AddComponent<WorldPickupBob2D>();
            return SaveAsPrefab(go, $"{PrefabFolder}/{name}.prefab");
        }

        private static GameObject BuildPrayerAltarPrefab(Sprite sprite, List<GodBlessingData> blessings)
        {
            GameObject go = new GameObject("Altar_Prayer");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 900;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.9f;
            PrayerAltarController2D altar = go.AddComponent<PrayerAltarController2D>();
            altar.allBlessings = blessings;
            CreateWorldLabel(go.transform, "AltarPrompt", new Vector3(0f, 1.05f, 0f), 2.3f, new Color(0.85f, 0.65f, 1f)).text = "Prayer Altar [F]\n(-25 Life -> Blessing)";
            return SaveAsPrefab(go, PrefabFolder + "/Altar_Prayer.prefab");
        }

        private static GameObject BuildGodShrineDealPrefab(Sprite altarSprite, List<GodBlessingData> blessings)
        {
            GameObject go = new GameObject("Shrine_GodPact");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.color = Color.white;
            sr.sortingOrder = 905;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.9f;
            GodShrineDeal2D pact = go.AddComponent<GodShrineDeal2D>();
            pact.blessingPool = new List<GodBlessingData>(blessings);
            CreateWorldLabel(go.transform, "PactLabel", new Vector3(0f, 1.05f, 0f), 2.2f, new Color(1f, 0.88f, 0.35f)).text = "God Pact Shrine [F]\n(-20 Life / 30 Soul Fire -> Blessing)";
            return SaveAsPrefab(go, PrefabFolder + "/Shrine_GodPact.prefab");
        }

        private static GameObject BuildOrbitalFamiliarPrefab(
            string prefabName,
            Sprite starSprite,
            Color tint,
            bool blockShots,
            float contactDamage,
            float angularSpeed,
            float hitCooldown)
        {
            GameObject go = new GameObject(prefabName);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = starSprite;
            sr.color = tint;
            sr.sortingOrder = 980;
            go.transform.localScale = Vector3.one * 0.72f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.36f;
            OrbitalFamiliar2D fam = go.AddComponent<OrbitalFamiliar2D>();
            fam.blockEnemyProjectiles = blockShots;
            fam.contactDamage = contactDamage;
            fam.angularSpeedDegrees = angularSpeed;
            fam.hitCooldownPerEnemy = hitCooldown;
            return SaveAsPrefab(go, $"{PrefabFolder}/{prefabName}.prefab");
        }

        private static HymnAttackData CreateUpgradedHymn(HymnAttackData source)
        {
            if (source == null) return null;
            string plusPath = $"{DataFolder}/{source.name}_Plus.asset";
            HymnAttackData plus = CreateOrReplaceAsset<HymnAttackData>(plusPath);
            plus.hymnName = source.hymnName + "+";
            plus.description = source.description + " (Forged+)";
            plus.cardArt = source.cardArt;
            plus.castStyle = source.castStyle;
            plus.beamTint = source.beamTint;
            plus.powerMultiplier = Mathf.Round(source.powerMultiplier * 1.25f * 100f) / 100f;
            plus.baseRecastDelay = Mathf.Max(0.2f, source.baseRecastDelay * 0.88f);
            plus.velocityMultiplier = source.velocityMultiplier;
            plus.reachMultiplier = source.reachMultiplier * 1.1f;
            plus.baseProjectilesPerCast = source.baseProjectilesPerCast;
            plus.spreadAngle = source.spreadAngle;
            plus.maxCharges = source.maxCharges > 0 ? source.maxCharges + 1 : 0;
            plus.chargeRechargeTime = Mathf.Max(1.0f, source.chargeRechargeTime * 0.88f);
            plus.devotionGrants = new List<GodDevotionGrant>(source.devotionGrants);
            if (plus.devotionGrants.Count > 0)
            {
                GodDevotionGrant boosted = plus.devotionGrants[0];
                boosted.amount += 1;
                plus.devotionGrants[0] = boosted;
            }
            source.upgradedVersion = plus;
            EditorUtility.SetDirty(source);
            EditorUtility.SetDirty(plus);
            return plus;
        }

        private static GameObject BuildWispMinionPrefab(Sprite sprite)
        {
            GameObject go = new GameObject("Minion_CosmicWisp");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.45f, 0.95f, 1f);
            sr.sortingOrder = 990;
            go.transform.localScale = Vector3.one * 0.5f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.35f;
            go.AddComponent<CosmicWispMinion2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Minion_CosmicWisp.prefab");
        }

        private static GameObject BuildFloorSpikesPrefab(Sprite sprite)
        {
            GameObject go = new GameObject("Hazard_FloorSpikes");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.95f, 0.95f, 1f);
            sr.sortingOrder = -210;
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.75f, 0.75f);
            go.AddComponent<FloorSpikes2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Hazard_FloorSpikes.prefab");
        }

        private static GameObject BuildVolatileCorePrefab(Sprite emberSprite)
        {
            GameObject go = new GameObject("Prop_VolatileCore");
            go.tag = "Environment";
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = emberSprite;
            sr.sortingOrder = 50;
            go.transform.localScale = Vector3.one * 1.15f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.42f;
            go.AddComponent<VolatileCoreProp2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Prop_VolatileCore.prefab");
        }

        private static GameObject BuildSacrificePadPrefab(
            Sprite starSprite,
            GameObject dustDrop,
            GameObject sparkDrop,
            GameObject goldenChest,
            GameObject relicPedestal)
        {
            GameObject go = new GameObject("Pad_SacrificeRune");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = starSprite;
            sr.color = Color.white;
            sr.sortingOrder = -190;
            go.transform.localScale = Vector3.one * 1.45f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.6f;
            SacrificeFloorPad2D pad = go.AddComponent<SacrificeFloorPad2D>();
            pad.dustPickupPrefab = dustDrop;
            pad.shatterSparkPickupPrefab = sparkDrop;
            pad.goldenChestPrefab = goldenChest;
            pad.relicPedestalPrefab = relicPedestal;
            CreateWorldLabel(go.transform, "SacrificeLabel", new Vector3(0f, 0.85f, 0f), 1.9f, new Color(1f, 0.42f, 0.48f)).text = "Sacrifice Rune\n(Step -> Escalating Gift)";
            return SaveAsPrefab(go, PrefabFolder + "/Pad_SacrificeRune.prefab");
        }

        private static TMP_InputField CreateSeedInputField(Transform parent, Vector2 anchoredPos, Vector2 size, Sprite bgSprite)
        {
            GameObject root = CreateUIRect("SeedInputField", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            Image bg = root.AddComponent<Image>();
            bg.sprite = bgSprite;
            bg.color = new Color(0.12f, 0.14f, 0.25f, 0.95f);

            GameObject textArea = CreateUIRect("TextArea", root.transform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-16, -6));
            textArea.AddComponent<RectMask2D>();

            TextMeshProUGUI placeholder = CreateTMP("Placeholder", textArea.transform, Vector2.zero, new Vector2(300, 26), "Custom Run Seed (Optional)...", 15, TextAlignmentOptions.Center);
            placeholder.color = new Color(0.6f, 0.68f, 0.85f, 0.65f);

            TextMeshProUGUI textComp = CreateTMP("Text", textArea.transform, Vector2.zero, new Vector2(300, 26), "", 16, TextAlignmentOptions.Center);
            textComp.color = new Color(0.85f, 0.95f, 1f, 1f);

            TMP_InputField input = root.AddComponent<TMP_InputField>();
            input.textViewport = textArea.GetComponent<RectTransform>();
            input.textComponent = textComp;
            input.placeholder = placeholder;
            input.characterLimit = 16;
            return input;
        }

        private static GameObject BuildChallengeShrinePrefab(Sprite altarSprite, List<GameObject> enemies, GameObject rewardChest)
        {
            GameObject go = new GameObject("Shrine_PillarTrial");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.color = Color.white;
            sr.sortingOrder = 900;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            ChallengeShrine2D shrine = go.AddComponent<ChallengeShrine2D>();
            shrine.enemyPrefabs = enemies;
            shrine.rewardPrefab = rewardChest;
            CreateWorldLabel(go.transform, "TrialLabel", new Vector3(0f, 1.0f, 0f), 2.0f, new Color(1f, 0.78f, 0.3f)).text = "Pillar Trial [F]\n(2 Waves -> Golden Chest)";
            return SaveAsPrefab(go, PrefabFolder + "/Shrine_PillarTrial.prefab");
        }

        private static GameObject BuildSoulBrazierPrefab(Sprite altarSprite)
        {
            GameObject go = new GameObject("SoulBrazier_Altar");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.sortingOrder = 905;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            go.AddComponent<SoulBrazier2D>();
            CreateWorldLabel(go.transform, "BrazierLabel", new Vector3(0f, 1.0f, 0f), 2.0f, new Color(0.55f, 0.92f, 1f)).text = "Soul Brazier [F]\n(-20 Life -> +20 SF & Cleanse)";
            return SaveAsPrefab(go, PrefabFolder + "/SoulBrazier_Altar.prefab");
        }

        private static GameObject BuildPrayerStatueBossPrefab(Sprite statueSprite, GameObject seraphPrefab, GameObject relicPedestal, GameObject keyPickup, GameObject soulFirePickup)
        {
            GameObject go = new GameObject("Prop_PrayerAngelStatue");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = statueSprite;
            sr.color = Color.white;
            sr.sortingOrder = 910;
            go.transform.localScale = Vector3.one * 1.15f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.55f;
            PrayerStatueBoss2D statue = go.AddComponent<PrayerStatueBoss2D>();
            statue.seraphEnemyPrefab = seraphPrefab;
            statue.relicPedestalPrefab = relicPedestal;
            statue.astralKeyPrefab = keyPickup;
            statue.soulFirePrefab = soulFirePickup;
            CreateWorldLabel(go.transform, "StatueLabel", new Vector3(0f, 1.05f, 0f), 1.9f, new Color(0.88f, 0.95f, 1f)).text = "Seraph Statue\n(Bomb [G] to Awaken)";
            return SaveAsPrefab(go, PrefabFolder + "/Prop_PrayerAngelStatue.prefab");
        }

        private static GameObject BuildSlotMachinePrefab(
            Sprite sprite,
            GameObject dust,
            GameObject heart,
            GameObject soulFire,
            GameObject key,
            GameObject spark,
            GameObject capsule,
            GameObject relicPedestal,
            GameObject wispAlly,
            GameObject ambushEnemy)
        {
            GameObject go = new GameObject("SlotMachine_WheelOfFate");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 905;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            CosmicSlotMachine2D slot = go.AddComponent<CosmicSlotMachine2D>();
            slot.dustPrefab = dust;
            slot.heartPrefab = heart;
            slot.soulFirePrefab = soulFire;
            slot.keyPrefab = key;
            slot.sparkPrefab = spark;
            slot.capsulePrefab = capsule;
            slot.relicPedestalPrefab = relicPedestal;
            slot.wispAllyPrefab = wispAlly;
            slot.ambushEnemyPrefab = ambushEnemy;
            CreateWorldLabel(go.transform, "SlotLabel", new Vector3(0f, 1.0f, 0f), 1.95f, new Color(1f, 0.88f, 0.35f)).text = "Wheel of Fate [F]\n(2 Dust to Spin)";
            return SaveAsPrefab(go, PrefabFolder + "/SlotMachine_WheelOfFate.prefab");
        }

        private static GameObject BuildGrimaceTurretPrefab(Sprite rockSprite, GameObject enemyProjPrefab)
        {
            GameObject go = new GameObject("Prop_StoneGrimaceTurret");
            go.tag = "Environment";
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = rockSprite;
            sr.sortingOrder = 100;
            go.transform.localScale = Vector3.one * 1.1f;
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.85f, 0.85f);
            CosmicGrimaceTurret2D turret = go.AddComponent<CosmicGrimaceTurret2D>();
            turret.enemyProjectilePrefab = enemyProjPrefab;
            return SaveAsPrefab(go, PrefabFolder + "/Prop_StoneGrimaceTurret.prefab");
        }

        private static GameObject BuildBloodBankPrefab(Sprite altarSprite, GameObject relicPedestalPrefab, List<EmotionItemData> relics)
        {
            GameObject go = new GameObject("CrimsonTithe_BloodBank");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.sortingOrder = 900;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            BloodBankMachine2D bank = go.AddComponent<BloodBankMachine2D>();
            bank.relicPickupPrefab = relicPedestalPrefab;
            bank.jackpotRelicPool = new List<EmotionItemData>(relics);
            CreateWorldLabel(go.transform, "BloodBankLabel", new Vector3(0f, 1.0f, 0f), 2.1f, new Color(1f, 0.45f, 0.5f)).text = "Crimson Tithe [F]\n(-15 Life -> Dust / Relic)";
            return SaveAsPrefab(go, PrefabFolder + "/CrimsonTithe_BloodBank.prefab");
        }

        private static GameObject BuildShootingFamiliarPrefab(Sprite sprite, GameObject projPrefab)
        {
            GameObject go = new GameObject("ShootingFamiliar_SisterEmber");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.92f, 0.65f, 1f);
            sr.sortingOrder = 960;
            go.transform.localScale = Vector3.one * 0.78f;
            go.AddComponent<TopDownYSort>();
            ShootingFamiliar2D fam = go.AddComponent<ShootingFamiliar2D>();
            fam.projectilePrefab = projPrefab;
            return SaveAsPrefab(go, PrefabFolder + "/ShootingFamiliar_SisterEmber.prefab");
        }

        private static GameObject BuildDustBeggarPrefab(Sprite sprite, List<GameObject> supplyDrops, GameObject relicPedestalPrefab, List<EmotionItemData> relics)
        {
            GameObject go = new GameObject("WanderingRemnant_DustBeggar");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 910;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            DustBeggarNPC2D beggar = go.AddComponent<DustBeggarNPC2D>();
            beggar.supplyPickupPrefabs = new List<GameObject>(supplyDrops);
            beggar.relicPickupPrefab = relicPedestalPrefab;
            beggar.payoutRelicPool = new List<EmotionItemData>(relics);
            CreateWorldLabel(go.transform, "BeggarLabel", new Vector3(0f, 0.95f, 0f), 2.0f, new Color(0.72f, 0.92f, 1f)).text = "Wandering Remnant [F]\n(Offer 3 Dust)";
            return SaveAsPrefab(go, PrefabFolder + "/WanderingRemnant_DustBeggar.prefab");
        }

        private static GameObject BuildKeyBeggarPrefab(Sprite sprite, List<GameObject> supplyDrops, GameObject relicPedestalPrefab, List<EmotionItemData> relics)
        {
            GameObject go = new GameObject("WardenOfKeys_KeyBeggar");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 910;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            KeyBeggarNPC2D beggar = go.AddComponent<KeyBeggarNPC2D>();
            beggar.supplyPrefabs = new List<GameObject>(supplyDrops);
            beggar.relicPickupPrefab = relicPedestalPrefab;
            beggar.payoutRelicPool = new List<EmotionItemData>(relics);
            CreateWorldLabel(go.transform, "KeyBeggarLabel", new Vector3(0f, 0.95f, 0f), 2.0f, new Color(1f, 0.88f, 0.4f)).text = "Warden of Keys [F]\n(Offer 1 Key)";
            return SaveAsPrefab(go, PrefabFolder + "/WardenOfKeys_KeyBeggar.prefab");
        }

        private static GameObject BuildBloodBeggarPrefab(Sprite sprite, List<GameObject> supplyDrops, GameObject relicPedestalPrefab, List<EmotionItemData> relics)
        {
            GameObject go = new GameObject("CrimsonMendicant_BloodBeggar");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 910;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            BloodBeggarNPC2D beggar = go.AddComponent<BloodBeggarNPC2D>();
            beggar.supplyPrefabs = new List<GameObject>(supplyDrops);
            beggar.relicPickupPrefab = relicPedestalPrefab;
            beggar.payoutRelicPool = new List<EmotionItemData>(relics);
            CreateWorldLabel(go.transform, "BloodBeggarLabel", new Vector3(0f, 0.95f, 0f), 2.0f, new Color(1f, 0.35f, 0.45f)).text = "Crimson Mendicant [F]\n(Offer 10 Base Life)";
            return SaveAsPrefab(go, PrefabFolder + "/CrimsonMendicant_BloodBeggar.prefab");
        }

        private static GameObject BuildFortuneAltarPrefab(Sprite altarSprite, List<GameObject> supplyDrops, GameObject pixiePickupPrefab, List<PixieData> pixies)
        {
            GameObject go = new GameObject("Oracle_FortuneAltar");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = altarSprite;
            sr.sortingOrder = 905;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.85f;
            FortuneAltar2D oracle = go.AddComponent<FortuneAltar2D>();
            oracle.supplyPrefabs = new List<GameObject>(supplyDrops);
            oracle.pixieWorldPrefab = pixiePickupPrefab;
            oracle.pixiePool = new List<PixieData>(pixies);
            CreateWorldLabel(go.transform, "OracleLabel", new Vector3(0f, 1.0f, 0f), 2.0f, new Color(0.84f, 0.65f, 1f)).text = "Oracle of ~ [F]\n(2 Dust -> Lore & Gift)";
            return SaveAsPrefab(go, PrefabFolder + "/Oracle_FortuneAltar.prefab");
        }

        private static GameObject BuildLavaHazardPrefab(Sprite sprite)
        {
            GameObject go = new GameObject("Hazard_LavaFissure");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = -200;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.55f;
            go.AddComponent<ArenaHazard2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Hazard_LavaFissure.prefab");
        }

        private static GameObject BuildBlightCloudPrefab(Sprite sprite)
        {
            GameObject go = new GameObject("Hazard_BlightCloud");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(1f, 1f, 1f, 0.85f);
            sr.sortingOrder = -180;
            go.transform.localScale = Vector3.one * 1.45f;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.95f;
            go.AddComponent<BlightCloudHazard2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Hazard_BlightCloud.prefab");
        }

        private static GameObject BuildDraftChestPrefab(Sprite sprite, List<HymnAttackData> pool)
        {
            GameObject go = new GameObject("DraftChest_Hymn");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 900;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.8f;
            HymnDraftChest2D chest = go.AddComponent<HymnDraftChest2D>();
            chest.availableHymnPool = pool;
            go.AddComponent<WorldPickupBob2D>().bobAmplitude = 0.05f;
            return SaveAsPrefab(go, PrefabFolder + "/DraftChest_Hymn.prefab");
        }

        private static GameObject BuildPortalPrefab(Sprite sprite)
        {
            GameObject go = new GameObject("Portal_Ascension");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 950;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.8f;
            go.AddComponent<FloorPortalTrigger2D>();
            return SaveAsPrefab(go, PrefabFolder + "/Portal_Ascension.prefab");
        }

        private static GameObject SaveAsPrefab(GameObject source, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(source, path);
            Object.DestroyImmediate(source);
            return prefab;
        }

        private static T CreateOrReplaceAsset<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            T instance = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(instance, path);
            return instance;
        }

        private static Material CreateBeamMaterial()
        {
            string path = RootFolder + "/StarBeamMat.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Sprites/Default");
            Material mat = new Material(shader);
            mat.color = new Color(0.88f, 0.96f, 1f, 0.95f);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { RootFolder, SpriteFolder, DataFolder, PrefabFolder };
            foreach (string d in dirs)
            {
                if (!AssetDatabase.IsValidFolder(d))
                {
                    string parent = Path.GetDirectoryName(d)?.Replace("\\", "/");
                    string folderName = Path.GetFileName(d);
                    AssetDatabase.CreateFolder(parent, folderName);
                }
            }
        }

        private static void EnsureRequiredTags(params string[] requiredTags)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");

            foreach (string tag in requiredTags)
            {
                bool found = false;
                for (int i = 0; i < tagsProp.arraySize; i++)
                {
                    if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    int index = tagsProp.arraySize;
                    tagsProp.InsertArrayElementAtIndex(index);
                    tagsProp.GetArrayElementAtIndex(index).stringValue = tag;
                }
            }

            tagManager.ApplyModifiedProperties();
        }
    }
}
#endif
