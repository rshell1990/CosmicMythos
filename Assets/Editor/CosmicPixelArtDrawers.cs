#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CosmicMythos.EditorTools
{
    /// <summary>
    /// Complete 16-bit cosmic pixel-art texture generator and importer for CosmicMythos 2D assets.
    /// Shared by CosmicMythosPrototypeBuilder and the standalone Rebuild 2D Sprite Assets menu command.
    /// </summary>
    public static class CosmicPixelArtDrawers
    {
        public const string SpriteFolder = "Assets/CosmicMythos/Sprites";

        public struct SpriteBundle
        {
            public Sprite island;
            public Sprite bridge;
            public Sprite barrier;
            public Sprite player;
            public Sprite playerLife;
            public Sprite playerElements;
            public Sprite playerFate;
            public Sprite playerDreams;
            public Sprite pixie;
            public Sprite chaser;
            public Sprite caster;
            public Sprite pulsar;
            public Sprite bomber;
            public Sprite weaver;
            public Sprite bossSolaris;
            public Sprite bossDeath;
            public Sprite bossElements;
            public Sprite bossFate;
            public Sprite bossDreams;
            public Sprite tear;
            public Sprite ember;
            public Sprite starNode;
            public Sprite lava;
            public Sprite rock;
            public Sprite tintedRock;
            public Sprite crystalPot;
            public Sprite spikes;
            public Sprite volatileCore;
            public Sprite grimaceTurret;
            public Sprite chest;
            public Sprite chestCosmic;
            public Sprite chestCrimson;
            public Sprite chestSpiked;
            public Sprite altar;
            public Sprite diceAltar;
            public Sprite slotMachine;
            public Sprite bloodBank;
            public Sprite fortuneOracle;
            public Sprite soulBrazier;
            public Sprite shopkeeperEffigy;
            public Sprite beggarDust;
            public Sprite beggarKey;
            public Sprite beggarBlood;
            public Sprite relicPedestal;
            public Sprite portal;
            public Sprite crawlspace;
            public Sprite heart;
            public Sprite dust;
            public Sprite key;
            public Sprite spark;
            public Sprite soulFire;
            public Sprite voidAsh;
            public Sprite battery;
            public Sprite capsule;
            public Sprite echoRunestone;
            public Sprite uiWhite;
            public Sprite uiVignette;
            public Sprite uiCardFrame;
            public Sprite cardFallback;
            public Sprite cardSolar;
            public Sprite cardChoir;
            public Sprite cardThread;
            public Sprite cardMirage;
            public Sprite cardBeam;
            public Sprite cardNova;
            public Sprite cardOrb;
            public Sprite relicCrown;
            public Sprite relicBladeFang;
            public Sprite relicOrbEye;
            public Sprite relicPrism;
            public Sprite relicRingHalo;
            public Sprite relicScrollTome;
            public Sprite relicMantleCloak;
            public Sprite relicPhialFlask;
            public Sprite relicSunCore;
            public Sprite relicPillarScepter;
            public Sprite relicCoinSeal;
            public Sprite relicSkullMask;
            public Sprite blightCloud;
            public Sprite sunlitSickle;
            public Sprite sacrificePad;
            public Sprite godPactAltar;
            public Sprite challengeAltar;
            public Sprite bossRushAltar;
            public Sprite angelStatue;
            public Sprite minibossEcho;
        }

        [MenuItem("CosmicMythos/Rebuild 2D Sprite Assets Only")]
        public static void RebuildAllSpritesMenu()
        {
            BuildAllSprites();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"CosmicMythos: Rebuilt all 2D pixel-art PNG sprites in {SpriteFolder}.");
        }

        public static SpriteBundle BuildAllSprites()
        {
            EnsureSpriteFolder();

            var s = new SpriteBundle
            {
                island = CreatePixelSprite("Island_Obsidian", 160, 120, DrawOctagonIsland),
                bridge = CreatePixelSprite("LightBridge", 48, 48, DrawSilverBridge),
                barrier = CreatePixelSprite("PillarBarrier", 24, 64, DrawPillarBarrier),
                player = CreatePixelSprite("Sibling_Cyan", 32, 32, (t, w, h) => DrawSiblingAspect(t, w, h, GodAspect.Death)),
                playerLife = CreatePixelSprite("Sibling_Life", 32, 32, (t, w, h) => DrawSiblingAspect(t, w, h, GodAspect.Life)),
                playerElements = CreatePixelSprite("Sibling_Elements", 32, 32, (t, w, h) => DrawSiblingAspect(t, w, h, GodAspect.Elements)),
                playerFate = CreatePixelSprite("Sibling_Fate", 32, 32, (t, w, h) => DrawSiblingAspect(t, w, h, GodAspect.Fate)),
                playerDreams = CreatePixelSprite("Sibling_Dreams", 32, 32, (t, w, h) => DrawSiblingAspect(t, w, h, GodAspect.Dreams)),
                pixie = CreatePixelSprite("Pixie_Orb", 16, 16, DrawPixieOrb),
                chaser = CreatePixelSprite("Enemy_VoidChaser", 28, 28, (t, w, h) => DrawVoidConstruct(t, w, h, horned: false)),
                caster = CreatePixelSprite("Enemy_OrbitalCaster", 28, 28, (t, w, h) => DrawVoidConstruct(t, w, h, horned: true)),
                pulsar = CreatePixelSprite("Enemy_RadialPulsar", 28, 28, DrawPulsarEye),
                bomber = CreatePixelSprite("Enemy_SolarBomber", 28, 28, DrawSolarBomber),
                weaver = CreatePixelSprite("Enemy_PhaseWeaver", 28, 28, DrawPhaseWeaver),
                bossSolaris = CreatePixelSprite("Boss_Solaris", 64, 64, DrawSolarisBoss),
                bossDeath = CreatePixelSprite("Boss_FracturedEcho", 64, 64, DrawFracturedEchoBoss),
                bossElements = CreatePixelSprite("Boss_UnformedChoir", 64, 64, DrawUnformedChoirBoss),
                bossFate = CreatePixelSprite("Boss_FateWeaver", 64, 64, DrawFateWeaverBoss),
                bossDreams = CreatePixelSprite("Boss_MirrorOfLonging", 64, 64, DrawMirrorLongingBoss),
                tear = CreatePixelSprite("Proj_WeepingStar", 16, 16, DrawWeepingStarProj),
                ember = CreatePixelSprite("Proj_EnemyEmber", 14, 14, DrawEnemyEmber),
                starNode = CreatePixelSprite("StarNode_Sphere", 20, 20, DrawStarNode),
                lava = CreatePixelSprite("LavaFissure", 40, 28, DrawLavaFissure),
                rock = CreatePixelSprite("Rock_Breakable", 24, 24, (t, w, h) => DrawBreakableRock(t, w, h, tinted: false)),
                tintedRock = CreatePixelSprite("Prop_TintedRock", 24, 24, (t, w, h) => DrawBreakableRock(t, w, h, tinted: true)),
                crystalPot = CreatePixelSprite("Prop_CrystalPot", 20, 24, DrawCrystalPot),
                spikes = CreatePixelSprite("Floor_Spikes", 24, 24, DrawFloorSpikes),
                volatileCore = CreatePixelSprite("Prop_VolatileCore", 24, 24, DrawVolatileCore),
                grimaceTurret = CreatePixelSprite("Prop_GrimaceTurret", 28, 28, DrawGrimaceTurret),
                chest = CreatePixelSprite("Chest_Hymn", 28, 24, (t, w, h) => DrawChestVariant(t, w, h, ChestArtKind.Golden)),
                chestCosmic = CreatePixelSprite("Chest_Cosmic", 28, 24, (t, w, h) => DrawChestVariant(t, w, h, ChestArtKind.Silver)),
                chestCrimson = CreatePixelSprite("Chest_Crimson", 28, 24, (t, w, h) => DrawChestVariant(t, w, h, ChestArtKind.Crimson)),
                chestSpiked = CreatePixelSprite("Chest_Spiked", 28, 24, (t, w, h) => DrawChestVariant(t, w, h, ChestArtKind.Spiked)),
                altar = CreatePixelSprite("Altar_Prayer", 32, 32, DrawPrayerAltar),
                diceAltar = CreatePixelSprite("Altar_Dice", 32, 32, DrawDiceAltar),
                slotMachine = CreatePixelSprite("Machine_Slot", 32, 36, DrawSlotMachine),
                bloodBank = CreatePixelSprite("Prop_BloodBank", 28, 32, DrawBloodBank),
                fortuneOracle = CreatePixelSprite("Prop_FortuneOracle", 28, 32, DrawFortuneOracle),
                soulBrazier = CreatePixelSprite("Prop_SoulBrazier", 28, 32, DrawSoulBrazier),
                shopkeeperEffigy = CreatePixelSprite("Prop_ShopkeeperEffigy", 28, 32, DrawShopkeeperEffigy),
                beggarDust = CreatePixelSprite("NPC_BeggarDust", 28, 28, (t, w, h) => DrawBeggar(t, w, h, new Color(0.55f, 0.78f, 1f), new Color(0.75f, 0.92f, 1f))),
                beggarKey = CreatePixelSprite("NPC_BeggarKey", 28, 28, (t, w, h) => DrawBeggar(t, w, h, new Color(0.75f, 0.62f, 0.2f), new Color(1f, 0.88f, 0.35f))),
                beggarBlood = CreatePixelSprite("NPC_BeggarBlood", 28, 28, (t, w, h) => DrawBeggar(t, w, h, new Color(0.68f, 0.16f, 0.28f), new Color(1f, 0.38f, 0.45f))),
                relicPedestal = CreatePixelSprite("Pedestal_Relic", 24, 28, DrawRelicPedestal),
                portal = CreatePixelSprite("Portal_Ascension", 36, 44, DrawAscensionPortal),
                crawlspace = CreatePixelSprite("Crawlspace_Rift", 32, 32, DrawCrawlspaceRift),
                heart = CreatePixelSprite("Pickup_Heart", 20, 20, (t, w, h) => DrawPixelHeart(t, w, h, new Color(0.96f, 0.2f, 0.32f), new Color(1f, 0.68f, 0.74f), new Color(0.52f, 0.06f, 0.14f))),
                dust = CreatePixelSprite("Pickup_Dust", 20, 20, DrawDustCrystal),
                key = CreatePixelSprite("Pickup_Key", 20, 20, DrawOrnateKey),
                spark = CreatePixelSprite("Pickup_Spark", 20, 20, DrawShatterBomb),
                soulFire = CreatePixelSprite("Pickup_SoulFire", 20, 20, (t, w, h) => DrawSoulFlameHeart(t, w, h, new Color(0.32f, 0.68f, 1f), new Color(0.75f, 0.95f, 1f))),
                voidAsh = CreatePixelSprite("Pickup_VoidAsh", 20, 20, (t, w, h) => DrawPixelHeart(t, w, h, new Color(0.34f, 0.14f, 0.56f), new Color(0.76f, 0.45f, 1f), new Color(0.14f, 0.05f, 0.24f))),
                battery = CreatePixelSprite("Pickup_StarlightCell", 20, 20, DrawStarlightCell),
                capsule = CreatePixelSprite("Pickup_Capsule", 20, 20, DrawCapsulePill),
                echoRunestone = CreatePixelSprite("Echo_Runestone", 20, 20, DrawEchoRunestone),
                uiWhite = CreatePixelSprite("UI_WhitePixel", 8, 8, (t, w, h) => FillRect(t, 0, 0, w, h, Color.white)),
                uiVignette = CreatePixelSprite("UI_DarknessVignette", 128, 128, DrawDarknessVignette),
                uiCardFrame = CreatePixelSprite("UI_CardFrame", 48, 64, DrawUICardFrame),
                cardFallback = CreatePixelSprite("Card_WeepingStar", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(0.28f, 0.85f, 1f), CardGlyph.Star)),
                cardSolar = CreatePixelSprite("Card_SolarLash", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(1f, 0.52f, 0.18f), CardGlyph.Sun)),
                cardChoir = CreatePixelSprite("Card_ElementalChoir", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(0.42f, 0.95f, 0.62f), CardGlyph.Prism)),
                cardThread = CreatePixelSprite("Card_ThreadNeedle", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(1f, 0.86f, 0.28f), CardGlyph.Lance)),
                cardMirage = CreatePixelSprite("Card_MirageBloom", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(0.82f, 0.48f, 1f), CardGlyph.Ring)),
                cardBeam = CreatePixelSprite("Card_PillarBeam", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(1f, 0.88f, 0.35f), CardGlyph.Pillar)),
                cardNova = CreatePixelSprite("Card_PillarSurge", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(0.48f, 0.96f, 0.82f), CardGlyph.Nova)),
                cardOrb = CreatePixelSprite("Card_ShatterOrb", 32, 32, (t, w, h) => DrawCardFrame(t, w, h, new Color(1f, 0.34f, 0.22f), CardGlyph.Orb)),
                relicCrown = CreatePixelSprite("Relic_Crown", 20, 20, DrawRelicCrown),
                relicBladeFang = CreatePixelSprite("Relic_BladeFang", 20, 20, DrawRelicBladeFang),
                relicOrbEye = CreatePixelSprite("Relic_OrbEye", 20, 20, DrawRelicOrbEye),
                relicPrism = CreatePixelSprite("Relic_Prism", 20, 20, DrawRelicPrism),
                relicRingHalo = CreatePixelSprite("Relic_RingHalo", 20, 20, DrawRelicRingHalo),
                relicScrollTome = CreatePixelSprite("Relic_ScrollTome", 20, 20, DrawRelicScrollTome),
                relicMantleCloak = CreatePixelSprite("Relic_MantleCloak", 20, 20, DrawRelicMantleCloak),
                relicPhialFlask = CreatePixelSprite("Relic_PhialFlask", 20, 20, DrawRelicPhialFlask),
                relicSunCore = CreatePixelSprite("Relic_SunCore", 20, 20, DrawRelicSunCore),
                relicPillarScepter = CreatePixelSprite("Relic_PillarScepter", 20, 20, DrawRelicPillarScepter),
                relicCoinSeal = CreatePixelSprite("Relic_CoinSeal", 20, 20, DrawRelicCoinSeal),
                relicSkullMask = CreatePixelSprite("Relic_SkullMask", 20, 20, DrawRelicSkullMask),
                blightCloud = CreatePixelSprite("Hazard_BlightCloud", 32, 32, DrawBlightCloud),
                sunlitSickle = CreatePixelSprite("Familiar_SunlitSickle", 20, 20, DrawSunlitSickle),
                sacrificePad = CreatePixelSprite("Pad_SacrificeRune", 28, 28, DrawSacrificePad),
                godPactAltar = CreatePixelSprite("Altar_GodPact", 32, 32, DrawGodPactAltar),
                challengeAltar = CreatePixelSprite("Altar_PillarTrial", 32, 32, DrawChallengeAltar),
                bossRushAltar = CreatePixelSprite("Altar_BossRush", 32, 32, DrawBossRushAltar),
                angelStatue = CreatePixelSprite("Prop_AngelStatue", 32, 36, DrawAngelStatue),
                minibossEcho = CreatePixelSprite("Miniboss_Echo", 36, 36, DrawMinibossEcho)
            };
            return s;
        }

        public static Sprite CreatePixelSprite(string name, int width, int height, System.Action<Texture2D, int, int> drawer)
        {
            EnsureSpriteFolder();
            string pngPath = $"{SpriteFolder}/{name}.png";
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color[] clear = new Color[width * height];
            tex.SetPixels(clear);
            drawer(tex, width, height);
            tex.Apply();

            File.WriteAllBytes(pngPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.filterMode = FilterMode.Point;
                importer.spritePixelsPerUnit = 16;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
        }

        private static void EnsureSpriteFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/CosmicMythos")) AssetDatabase.CreateFolder("Assets", "CosmicMythos");
            if (!AssetDatabase.IsValidFolder(SpriteFolder)) AssetDatabase.CreateFolder("Assets/CosmicMythos", "Sprites");
        }

        private enum CardGlyph { Star, Sun, Prism, Lance, Ring, Pillar, Nova, Orb }
        private enum ChestArtKind { Golden, Silver, Crimson, Spiked }

        private static void DrawOctagonIsland(Texture2D t, int w, int h)
        {
            Vector2 c = new Vector2(w * 0.5f, h * 0.5f);
            Color deepBase = new Color(0.1f, 0.08f, 0.15f);
            Color stoneMid = new Color(0.14f, 0.11f, 0.2f);
            Color bevelTop = new Color(0.24f, 0.2f, 0.34f);
            Color rimEdge = new Color(0.32f, 0.26f, 0.44f);
            Color cliffUnder = new Color(0.06f, 0.05f, 0.1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = Mathf.Abs(x - c.x) / (w * 0.45f);
                    float ny = Mathf.Abs(y - c.y) / (h * 0.43f);
                    float oct = Mathf.Max(nx, ny, (nx + ny) * 0.71f);
                    if (oct <= 1.0f)
                    {
                        Color col = deepBase;
                        if (oct > 0.93f) col = y < c.y ? cliffUnder : rimEdge;
                        else if (oct > 0.87f) col = bevelTop;
                        else if (((x * 13 + y * 7) % 53) == 0) col = stoneMid;
                        else if (((x * 29 + y * 17) % 197) == 0 && oct < 0.82f) col = new Color(0.35f, 0.24f, 0.52f);
                        t.SetPixel(x, y, col);
                    }
                    else if (y < c.y && y > 3)
                    {
                        float nyDrop = Mathf.Abs((y + 6) - c.y) / (h * 0.43f);
                        float octDrop = Mathf.Max(nx, nyDrop, (nx + nyDrop) * 0.71f);
                        if (octDrop <= 0.98f) t.SetPixel(x, y, cliffUnder);
                    }
                }
            }

            DrawLine(t, w / 4, h / 2, w - w / 4, h / 2, new Color(0.16f, 0.13f, 0.23f));
            DrawLine(t, w / 2, h / 4, w / 2, h - h / 4, new Color(0.16f, 0.13f, 0.23f));
            DrawDiamondOutline(t, w / 2, h / 2, 18, new Color(0.26f, 0.22f, 0.38f));
        }

        private static void DrawSilverBridge(Texture2D t, int w, int h)
        {
            Color rail = new Color(0.78f, 0.9f, 1f, 0.95f);
            Color lattice = new Color(0.55f, 0.72f, 0.94f, 0.82f);
            Color glass = new Color(0.18f, 0.24f, 0.38f, 0.62f);

            FillRect(t, 5, 0, w - 10, h, glass);
            FillRect(t, 4, 0, 2, h, rail);
            FillRect(t, w - 6, 0, 2, h, rail);
            for (int y = 0; y < h; y++)
                for (int x = 6; x < w - 6; x++)
                    if ((x + y) % 8 == 0 || (x - y + 64) % 8 == 0) t.SetPixel(x, y, lattice);
            FillRect(t, w / 2 - 1, 0, 2, h, new Color(0.82f, 0.95f, 1f, 0.45f));
        }

        private static void DrawPillarBarrier(Texture2D t, int w, int h)
        {
            for (int y = 0; y < h; y++)
            {
                for (int x = 3; x < w - 3; x++)
                {
                    float dist = Mathf.Abs(x - w * 0.5f) / (w * 0.5f - 3f);
                    Color c = dist < 0.35f
                        ? new Color(0.9f, 0.99f, 1f, 0.95f)
                        : (dist < 0.72f ? new Color(0.45f, 0.82f, 1f, 0.72f) : new Color(0.28f, 0.55f, 0.95f, 0.35f));
                    if (y < 4 || y >= h - 4) c.a *= 0.65f;
                    t.SetPixel(x, y, c);
                }
            }
        }

        private static void DrawSiblingAspect(Texture2D t, int w, int h, GodAspect aspect)
        {
            Color shadow, robe, head, accent;
            switch (aspect)
            {
                case GodAspect.Life:
                    shadow = new Color(0.48f, 0.12f, 0.08f);
                    robe = new Color(0.92f, 0.34f, 0.14f);
                    head = new Color(1f, 0.88f, 0.52f);
                    accent = new Color(1f, 0.95f, 0.35f);
                    break;
                case GodAspect.Elements:
                    shadow = new Color(0.1f, 0.36f, 0.28f);
                    robe = new Color(0.24f, 0.78f, 0.56f);
                    head = new Color(0.82f, 1f, 0.9f);
                    accent = new Color(0.45f, 0.92f, 1f);
                    break;
                case GodAspect.Fate:
                    shadow = new Color(0.18f, 0.14f, 0.28f);
                    robe = new Color(0.36f, 0.26f, 0.54f);
                    head = new Color(1f, 0.92f, 0.65f);
                    accent = new Color(1f, 0.82f, 0.22f);
                    break;
                case GodAspect.Dreams:
                    shadow = new Color(0.24f, 0.14f, 0.44f);
                    robe = new Color(0.62f, 0.36f, 0.92f);
                    head = new Color(0.92f, 0.82f, 1f);
                    accent = new Color(0.55f, 0.92f, 1f);
                    break;
                default:
                    shadow = new Color(0.14f, 0.42f, 0.58f);
                    robe = new Color(0.26f, 0.78f, 0.92f);
                    head = new Color(0.75f, 0.98f, 1f);
                    accent = Color.white;
                    break;
            }

            DrawEllipse(t, w / 2, 4, 6, 2, new Color(0.05f, 0.06f, 0.14f, 0.65f));
            FillRect(t, 11, 5, 10, 10, shadow);
            FillRect(t, 12, 6, 8, 9, robe);
            FillRect(t, 12, 4, 3, 3, head);
            FillRect(t, 17, 4, 3, 3, head);
            FillRect(t, 8, 9, 3, 5, robe);
            FillRect(t, 21, 9, 3, 5, robe);
            DrawCircle(t, w / 2, 21, 6, shadow);
            DrawCircle(t, w / 2, 21, 5, head);
            FillRect(t, 12, 20, 2, 3, shadow);
            FillRect(t, 18, 20, 2, 3, shadow);
            SetPixelSafe(t, 13, 21, aspect == GodAspect.Life ? accent : Color.white);
            SetPixelSafe(t, 18, 21, aspect == GodAspect.Life ? accent : Color.white);
            FillRect(t, 15, 11, 2, 3, accent);

            // Signature headgear crest per Sibling
            if (aspect == GodAspect.Life)
            {
                FillRect(t, 10, 26, 2, 4, accent);
                FillRect(t, 20, 26, 2, 4, accent);
            }
            else if (aspect == GodAspect.Elements)
            {
                FillRect(t, 11, 27, 2, 2, new Color(1f, 0.42f, 0.18f));
                FillRect(t, 15, 28, 2, 2, accent);
                FillRect(t, 19, 27, 2, 2, new Color(0.45f, 0.95f, 0.55f));
            }
            else if (aspect == GodAspect.Fate)
            {
                FillRect(t, 15, 24, 2, 3, accent);
                DrawLine(t, 11, 26, 21, 26, accent);
            }
            else if (aspect == GodAspect.Dreams)
            {
                DrawLine(t, 10, 26, 13, 29, accent);
                DrawLine(t, 22, 26, 19, 29, accent);
            }
        }

        private static void DrawPixieOrb(Texture2D t, int w, int h)
        {
            Color wing = new Color(0.78f, 0.96f, 1f, 0.85f);
            FillRect(t, 2, 8, 3, 4, wing);
            FillRect(t, 11, 8, 3, 4, wing);
            DrawCircle(t, w / 2, h / 2, 4, new Color(0.35f, 0.92f, 1f, 0.92f));
            DrawCircle(t, w / 2, h / 2, 2, Color.white);
        }

        private static void DrawVoidConstruct(Texture2D t, int w, int h, bool horned)
        {
            Color outline = new Color(0.14f, 0.06f, 0.24f);
            Color body = new Color(0.32f, 0.14f, 0.52f);
            Color highlight = new Color(0.48f, 0.24f, 0.72f);
            Color eye = new Color(1f, 0.18f, 0.28f);

            DrawEllipse(t, w / 2, 4, 7, 2, new Color(0.05f, 0.04f, 0.1f, 0.65f));
            DrawCircle(t, w / 2, 13, 9, outline);
            DrawCircle(t, w / 2, 13, 7, body);
            DrawCircle(t, w / 2 - 1, 15, 4, highlight);
            FillRect(t, 6, 7, 3, 4, body);
            FillRect(t, 19, 7, 3, 4, body);

            if (horned)
            {
                FillRect(t, 7, 20, 3, 6, outline);
                FillRect(t, 18, 20, 3, 6, outline);
                FillRect(t, 8, 21, 2, 4, new Color(0.68f, 0.28f, 0.88f));
                FillRect(t, 18, 21, 2, 4, new Color(0.68f, 0.28f, 0.88f));
            }
            else
            {
                FillRect(t, 10, 20, 8, 3, highlight);
            }

            FillRect(t, 9, 13, 3, 2, eye);
            FillRect(t, 16, 13, 3, 2, eye);
            SetPixelSafe(t, 10, 14, Color.white);
            SetPixelSafe(t, 17, 14, Color.white);
        }

        private static void DrawPulsarEye(Texture2D t, int w, int h)
        {
            DrawCircle(t, w / 2, h / 2, 10, new Color(0.22f, 0.1f, 0.36f));
            DrawCircle(t, w / 2, h / 2, 7, new Color(0.58f, 0.2f, 0.75f));
            DrawCircle(t, w / 2, h / 2, 4, new Color(1f, 0.45f, 0.85f));
            FillRect(t, w / 2 - 1, h / 2 - 2, 2, 4, Color.white);
            FillRect(t, w / 2 - 1, 1, 2, 4, new Color(0.85f, 0.55f, 1f));
            FillRect(t, w / 2 - 1, h - 5, 2, 4, new Color(0.85f, 0.55f, 1f));
            FillRect(t, 1, h / 2 - 1, 4, 2, new Color(0.85f, 0.55f, 1f));
            FillRect(t, w - 5, h / 2 - 1, 4, 2, new Color(0.85f, 0.55f, 1f));
        }

        private static void DrawSolarBomber(Texture2D t, int w, int h)
        {
            DrawCircle(t, w / 2, 13, 8, new Color(0.45f, 0.12f, 0.08f));
            DrawCircle(t, w / 2, 13, 6, new Color(0.95f, 0.38f, 0.12f));
            DrawCircle(t, w / 2, 13, 3, new Color(1f, 0.86f, 0.25f));
            FillRect(t, 10, 20, 8, 4, new Color(1f, 0.58f, 0.18f));
            FillRect(t, 9, 13, 2, 2, Color.white);
            FillRect(t, 17, 13, 2, 2, Color.white);
        }

        private static void DrawPhaseWeaver(Texture2D t, int w, int h)
        {
            DrawCircle(t, w / 2, 15, 7, new Color(0.32f, 0.18f, 0.55f));
            DrawDiamondOutline(t, w / 2, 14, 10, new Color(1f, 0.86f, 0.38f));
            FillRect(t, 11, 5, 6, 8, new Color(0.48f, 0.28f, 0.78f));
            FillRect(t, 10, 15, 2, 2, new Color(1f, 0.92f, 0.45f));
            FillRect(t, 16, 15, 2, 2, new Color(1f, 0.92f, 0.45f));
        }

        private static void DrawSolarisBoss(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            for (int i = 0; i < 12; i++)
            {
                float rad = i * Mathf.PI / 6f;
                DrawLine(t, cx, cy, cx + Mathf.RoundToInt(Mathf.Cos(rad) * 28f), cy + Mathf.RoundToInt(Mathf.Sin(rad) * 28f), new Color(1f, 0.42f, 0.1f, 0.9f));
            }
            DrawCircle(t, cx, cy, 22, new Color(0.82f, 0.2f, 0.08f));
            DrawCircle(t, cx, cy, 18, new Color(1f, 0.52f, 0.12f));
            DrawCircle(t, cx, cy, 13, new Color(1f, 0.84f, 0.26f));
            DrawLine(t, cx - 15, cy + 8, cx - 2, cy + 1, new Color(0.24f, 0.04f, 0.06f));
            DrawLine(t, cx - 2, cy + 1, cx + 14, cy - 9, new Color(0.24f, 0.04f, 0.06f));
            FillRect(t, cx - 9, cy + 3, 5, 3, Color.white);
            FillRect(t, cx + 4, cy + 3, 5, 3, Color.white);
        }

        private static void DrawFracturedEchoBoss(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            DrawDiamondFilled(t, cx, cy, 24, new Color(0.22f, 0.45f, 0.88f));
            DrawDiamondFilled(t, cx, cy, 18, new Color(0.45f, 0.82f, 1f));
            DrawDiamondFilled(t, cx, cy, 9, Color.white);
            DrawDiamondFilled(t, 10, 14, 5, new Color(0.65f, 0.92f, 1f));
            DrawDiamondFilled(t, w - 10, 14, 5, new Color(0.65f, 0.92f, 1f));
            DrawDiamondFilled(t, 10, h - 14, 5, new Color(0.65f, 0.92f, 1f));
            DrawDiamondFilled(t, w - 10, h - 14, 5, new Color(0.65f, 0.92f, 1f));
        }

        private static void DrawUnformedChoirBoss(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            DrawCircle(t, cx, cy, 18, new Color(0.24f, 0.28f, 0.34f));
            DrawCircle(t, cx, cy, 13, new Color(0.42f, 0.48f, 0.56f));
            DrawCircle(t, cx, cy, 6, new Color(0.65f, 0.95f, 0.72f));
            DrawCircle(t, cx, cy + 23, 5, new Color(1f, 0.38f, 0.14f));
            DrawCircle(t, cx, cy - 23, 5, new Color(0.32f, 0.72f, 1f));
            DrawCircle(t, cx - 23, cy, 5, new Color(0.75f, 0.98f, 0.82f));
            DrawCircle(t, cx + 23, cy, 5, new Color(0.62f, 0.48f, 0.28f));
        }

        private static void DrawFateWeaverBoss(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            Color gold = new Color(1f, 0.86f, 0.3f);
            Color thread = new Color(1f, 0.95f, 0.72f, 0.85f);
            DrawLine(t, 8, 8, w - 8, h - 8, thread);
            DrawLine(t, 8, h - 8, w - 8, 8, thread);
            DrawLine(t, cx, 4, cx, h - 4, thread);
            DrawLine(t, 4, cy, w - 4, cy, thread);
            DrawDiamondFilled(t, cx, cy + 10, 12, gold);
            DrawDiamondFilled(t, cx, cy - 10, 12, gold);
            DrawCircle(t, cx, cy, 6, Color.white);
        }

        private static void DrawMirrorLongingBoss(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            FillRect(t, 16, 8, 32, 48, new Color(0.48f, 0.28f, 0.75f));
            FillRect(t, 20, 12, 24, 40, new Color(0.18f, 0.1f, 0.32f));
            DrawLine(t, 20, 42, 42, 22, new Color(0.78f, 0.58f, 1f));
            DrawLine(t, 24, 16, 38, 46, new Color(0.78f, 0.58f, 1f));
            FillRect(t, cx - 7, cy + 4, 4, 3, new Color(0.92f, 0.75f, 1f));
            FillRect(t, cx + 3, cy + 4, 4, 3, new Color(0.92f, 0.75f, 1f));
        }

        private static void DrawWeepingStarProj(Texture2D t, int w, int h)
        {
            DrawCircle(t, w / 2, h / 2, 6, new Color(0.32f, 0.88f, 1f, 0.85f));
            DrawCircle(t, w / 2, h / 2, 4, new Color(0.68f, 0.98f, 1f, 0.95f));
            DrawCircle(t, w / 2, h / 2, 2, Color.white);
        }

        private static void DrawEnemyEmber(Texture2D t, int w, int h)
        {
            DrawCircle(t, w / 2, h / 2, 5, new Color(1f, 0.26f, 0.12f));
            DrawCircle(t, w / 2, h / 2, 3, new Color(1f, 0.78f, 0.22f));
            SetPixelSafe(t, w / 2, h / 2, Color.white);
        }

        private static void DrawStarNode(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            DrawLine(t, cx, 1, cx, h - 2, new Color(0.72f, 0.92f, 1f, 0.75f));
            DrawLine(t, 1, cy, w - 2, cy, new Color(0.72f, 0.92f, 1f, 0.75f));
            DrawCircle(t, cx, cy, 5, new Color(0.75f, 0.94f, 1f, 0.95f));
            DrawCircle(t, cx, cy, 3, Color.white);
        }

        private static void DrawLavaFissure(Texture2D t, int w, int h)
        {
            for (int x = 3; x < w - 3; x++)
            {
                int y = h / 2 + Mathf.RoundToInt(Mathf.Sin(x * 0.32f) * 4f);
                FillRect(t, x, y - 3, 2, 7, new Color(0.28f, 0.08f, 0.06f));
                FillRect(t, x, y - 2, 2, 4, new Color(1f, 0.38f, 0.08f));
                SetPixelSafe(t, x, y, new Color(1f, 0.88f, 0.3f));
            }
        }

        private static void DrawBreakableRock(Texture2D t, int w, int h, bool tinted)
        {
            Color dark = tinted ? new Color(0.14f, 0.26f, 0.36f) : new Color(0.18f, 0.16f, 0.26f);
            Color mid = tinted ? new Color(0.28f, 0.56f, 0.72f) : new Color(0.32f, 0.29f, 0.42f);
            Color hi = tinted ? new Color(0.45f, 0.82f, 0.95f) : new Color(0.45f, 0.42f, 0.56f);
            DrawCircle(t, w / 2, h / 2, 9, dark);
            DrawCircle(t, w / 2, h / 2 + 1, 7, mid);
            DrawCircle(t, w / 2 - 2, h / 2 + 3, 4, hi);
            if (tinted)
            {
                DrawLine(t, 8, 8, 16, 16, new Color(0.75f, 0.98f, 1f));
                DrawLine(t, 8, 16, 16, 8, new Color(0.75f, 0.98f, 1f));
            }
            else
            {
                DrawLine(t, 8, 10, 14, 15, dark);
            }
        }

        private static void DrawCrystalPot(Texture2D t, int w, int h)
        {
            DrawDiamondFilled(t, 10, 11, 7, new Color(0.24f, 0.58f, 0.84f));
            DrawDiamondFilled(t, 10, 13, 5, new Color(0.55f, 0.92f, 1f));
            FillRect(t, 9, 13, 2, 5, Color.white);
            FillRect(t, 6, 4, 8, 3, new Color(0.18f, 0.22f, 0.34f));
        }

        private static void DrawVolatileCore(Texture2D t, int w, int h)
        {
            DrawCircle(t, 12, 12, 9, new Color(0.28f, 0.08f, 0.08f));
            DrawCircle(t, 12, 12, 7, new Color(0.88f, 0.28f, 0.1f));
            DrawCircle(t, 12, 12, 4, new Color(1f, 0.85f, 0.25f));
            DrawLine(t, 6, 12, 18, 12, new Color(0.22f, 0.06f, 0.06f));
        }

        private static void DrawGrimaceTurret(Texture2D t, int w, int h)
        {
            FillRect(t, 4, 3, w - 8, h - 6, new Color(0.22f, 0.2f, 0.3f));
            FillRect(t, 6, 5, w - 12, h - 10, new Color(0.38f, 0.36f, 0.48f));
            FillRect(t, 8, 16, 4, 3, new Color(1f, 0.42f, 0.18f));
            FillRect(t, 16, 16, 4, 3, new Color(1f, 0.42f, 0.18f));
            FillRect(t, 9, 8, 10, 4, new Color(0.12f, 0.1f, 0.18f));
        }

        private static void DrawFloorSpikes(Texture2D t, int w, int h)
        {
            FillRect(t, 2, 2, w - 4, h - 4, new Color(0.18f, 0.18f, 0.26f, 0.9f));
            int[] xs = { 6, 12, 18 };
            int[] ys = { 6, 14 };
            foreach (int sx in xs)
                foreach (int sy in ys)
                {
                    FillRect(t, sx - 1, sy, 3, 4, new Color(0.75f, 0.8f, 0.92f));
                    SetPixelSafe(t, sx, sy + 4, Color.white);
                }
        }

        private static void DrawChestVariant(Texture2D t, int w, int h, ChestArtKind kind)
        {
            Color border = kind == ChestArtKind.Golden ? new Color(0.42f, 0.28f, 0.08f)
                : (kind == ChestArtKind.Crimson ? new Color(0.28f, 0.05f, 0.1f) : new Color(0.2f, 0.22f, 0.32f));
            Color body = kind == ChestArtKind.Golden ? new Color(0.78f, 0.54f, 0.14f)
                : (kind == ChestArtKind.Crimson ? new Color(0.68f, 0.14f, 0.24f) : new Color(0.46f, 0.52f, 0.66f));
            Color lid = kind == ChestArtKind.Golden ? new Color(1f, 0.85f, 0.28f)
                : (kind == ChestArtKind.Crimson ? new Color(0.92f, 0.25f, 0.38f) : new Color(0.7f, 0.78f, 0.92f));

            FillRect(t, 3, 3, w - 6, h - 6, border);
            FillRect(t, 4, 4, w - 8, h - 8, body);
            FillRect(t, 5, 13, w - 10, 5, lid);
            FillRect(t, 4, 11, w - 8, 2, border);
            FillRect(t, w / 2 - 2, 9, 4, 5, kind == ChestArtKind.Crimson ? new Color(1f, 0.45f, 0.55f) : Color.white);

            if (kind == ChestArtKind.Spiked)
            {
                Color spk = new Color(0.95f, 0.25f, 0.32f);
                FillRect(t, 1, 7, 2, 3, spk);
                FillRect(t, 1, 13, 2, 3, spk);
                FillRect(t, w - 3, 7, 2, 3, spk);
                FillRect(t, w - 3, 13, 2, 3, spk);
                FillRect(t, 8, h - 3, 3, 2, spk);
                FillRect(t, w - 11, h - 3, 3, 2, spk);
            }
        }

        private static void DrawPrayerAltar(Texture2D t, int w, int h)
        {
            FillRect(t, 6, 3, w - 12, 4, new Color(0.32f, 0.32f, 0.46f));
            FillRect(t, 8, 7, w - 16, 11, new Color(0.48f, 0.48f, 0.65f));
            FillRect(t, 7, 17, w - 14, 2, new Color(1f, 0.85f, 0.35f));
            DrawCircle(t, w / 2, 24, 6, new Color(0.75f, 0.45f, 1f));
            DrawCircle(t, w / 2, 24, 3, Color.white);
        }

        private static void DrawDiceAltar(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 5, w - 10, h - 10, new Color(0.18f, 0.36f, 0.52f));
            FillRect(t, 7, 7, w - 14, h - 14, new Color(0.32f, 0.72f, 0.92f));
            FillRect(t, 9, 9, 4, 4, Color.white);
            FillRect(t, w - 13, h - 13, 4, 4, Color.white);
            FillRect(t, w / 2 - 2, h / 2 - 2, 4, 4, Color.white);
        }

        private static void DrawSlotMachine(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 3, w - 10, h - 8, new Color(0.55f, 0.38f, 0.14f));
            FillRect(t, 7, 5, w - 14, h - 12, new Color(0.95f, 0.76f, 0.25f));
            FillRect(t, 8, 18, w - 16, 8, new Color(0.12f, 0.12f, 0.2f));
            FillRect(t, 10, 20, 3, 4, Color.white);
            FillRect(t, 15, 20, 3, 4, new Color(1f, 0.35f, 0.4f));
            FillRect(t, 20, 20, 3, 4, new Color(0.45f, 0.95f, 1f));
            FillRect(t, w - 4, 14, 2, 12, Color.white);
            DrawCircle(t, w - 3, 27, 2, new Color(1f, 0.22f, 0.32f));
        }

        private static void DrawBloodBank(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 3, w - 10, h - 6, new Color(0.42f, 0.1f, 0.16f));
            FillRect(t, 7, 5, w - 14, h - 10, new Color(0.78f, 0.22f, 0.32f));
            FillRect(t, 9, 16, w - 18, 9, new Color(0.14f, 0.06f, 0.1f));
            FillRect(t, 12, 18, 4, 5, new Color(1f, 0.35f, 0.45f));
            FillRect(t, w - 5, 9, 3, 8, new Color(0.75f, 0.82f, 0.92f));
        }

        private static void DrawFortuneOracle(Texture2D t, int w, int h)
        {
            FillRect(t, 7, 3, w - 14, 10, new Color(0.28f, 0.24f, 0.42f));
            FillRect(t, 6, 13, w - 12, 2, new Color(1f, 0.85f, 0.3f));
            DrawCircle(t, w / 2, 21, 7, new Color(0.55f, 0.32f, 0.92f));
            DrawCircle(t, w / 2 - 2, 23, 3, new Color(0.92f, 0.78f, 1f));
        }

        private static void DrawSoulBrazier(Texture2D t, int w, int h)
        {
            FillRect(t, 6, 3, w - 12, 10, new Color(0.22f, 0.24f, 0.34f));
            FillRect(t, 4, 12, w - 8, 4, new Color(0.38f, 0.42f, 0.56f));
            DrawCircle(t, w / 2, 21, 6, new Color(0.32f, 0.68f, 1f));
            DrawCircle(t, w / 2, 22, 3, new Color(0.82f, 0.98f, 1f));
        }

        private static void DrawShopkeeperEffigy(Texture2D t, int w, int h)
        {
            FillRect(t, 8, 3, 12, 14, new Color(0.32f, 0.32f, 0.4f));
            DrawCircle(t, w / 2, 22, 6, new Color(0.45f, 0.45f, 0.54f));
            FillRect(t, 11, 21, 2, 2, new Color(0.14f, 0.14f, 0.2f));
            FillRect(t, 15, 21, 2, 2, new Color(0.14f, 0.14f, 0.2f));
        }

        private static void DrawBeggar(Texture2D t, int w, int h, Color cloak, Color trim)
        {
            DrawEllipse(t, w / 2, 4, 6, 2, new Color(0.05f, 0.05f, 0.1f, 0.6f));
            FillRect(t, 9, 5, 10, 12, cloak);
            FillRect(t, 12, 5, 4, 10, trim);
            DrawCircle(t, w / 2, 20, 5, cloak);
            FillRect(t, 11, 19, 2, 2, Color.white);
            FillRect(t, 15, 19, 2, 2, Color.white);
        }

        private static void DrawRelicPedestal(Texture2D t, int w, int h)
        {
            FillRect(t, 4, 2, w - 8, 4, new Color(0.35f, 0.38f, 0.48f));
            FillRect(t, 6, 6, w - 12, 10, new Color(0.56f, 0.62f, 0.74f));
            FillRect(t, 5, 16, w - 10, 3, new Color(0.78f, 0.86f, 0.98f));
            DrawCircle(t, w / 2, 22, 4, new Color(0.4f, 0.95f, 0.85f, 0.85f));
        }

        private static void DrawAscensionPortal(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            DrawEllipse(t, cx, cy, 15, 19, new Color(0.25f, 0.45f, 0.95f, 0.85f));
            DrawEllipse(t, cx, cy, 11, 15, new Color(0.52f, 0.9f, 1f, 0.95f));
            DrawEllipse(t, cx, cy, 6, 9, Color.white);
        }

        private static void DrawCrawlspaceRift(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 5, w - 10, h - 10, new Color(0.18f, 0.42f, 0.62f));
            FillRect(t, 7, 7, w - 14, h - 14, new Color(0.05f, 0.08f, 0.16f));
            FillRect(t, 10, 7, 2, h - 14, new Color(0.55f, 0.92f, 1f));
            FillRect(t, 20, 7, 2, h - 14, new Color(0.55f, 0.92f, 1f));
            for (int y = 10; y < h - 8; y += 5) FillRect(t, 10, y, 12, 2, new Color(0.55f, 0.92f, 1f));
        }

        private static void DrawPixelHeart(Texture2D t, int w, int h, Color fill, Color shine, Color rim)
        {
            int cx = w / 2, cy = h / 2;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - cx) / 7f;
                    float ny = (y - cy + 1) / 6f;
                    float eq = Mathf.Pow(nx * nx + ny * ny - 0.55f, 3f) - nx * nx * ny * ny * ny;
                    if (eq <= 0f) t.SetPixel(x, y, eq > -0.06f ? rim : fill);
                }
            FillRect(t, cx - 4, cy + 2, 2, 2, shine);
        }

        private static void DrawSoulFlameHeart(Texture2D t, int w, int h, Color fill, Color core)
        {
            DrawPixelHeart(t, w, h, fill, core, new Color(0.12f, 0.24f, 0.55f));
            FillRect(t, w / 2 - 1, h / 2 + 5, 2, 3, core);
        }

        private static void DrawDustCrystal(Texture2D t, int w, int h)
        {
            DrawDiamondFilled(t, w / 2, h / 2, 7, new Color(0.42f, 0.65f, 0.95f));
            DrawDiamondFilled(t, w / 2, h / 2, 5, new Color(0.78f, 0.94f, 1f));
            FillRect(t, w / 2 - 1, h / 2, 2, 3, Color.white);
        }

        private static void DrawOrnateKey(Texture2D t, int w, int h)
        {
            Color gold = new Color(1f, 0.84f, 0.22f);
            Color rim = new Color(0.62f, 0.42f, 0.08f);
            DrawCircle(t, 7, 13, 4, rim);
            DrawCircle(t, 7, 13, 3, gold);
            DrawCircle(t, 7, 13, 1, new Color(0, 0, 0, 0));
            FillRect(t, 9, 10, 7, 2, gold);
            FillRect(t, 13, 8, 2, 2, gold);
            FillRect(t, 16, 7, 2, 3, gold);
        }

        private static void DrawShatterBomb(Texture2D t, int w, int h)
        {
            DrawCircle(t, 9, 8, 6, new Color(0.16f, 0.14f, 0.24f));
            DrawCircle(t, 8, 9, 4, new Color(0.32f, 0.28f, 0.44f));
            FillRect(t, 11, 13, 2, 3, new Color(0.75f, 0.65f, 0.5f));
            DrawCircle(t, 14, 16, 2, new Color(1f, 0.55f, 0.12f));
            SetPixelSafe(t, 14, 16, Color.white);
        }

        private static void DrawStarlightCell(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 3, 10, 13, new Color(0.18f, 0.28f, 0.42f));
            FillRect(t, 8, 16, 4, 2, new Color(0.85f, 0.92f, 1f));
            FillRect(t, 6, 4, 8, 11, new Color(0.32f, 0.88f, 1f));
            FillRect(t, 7, 6, 6, 7, new Color(0.85f, 0.98f, 1f));
            FillRect(t, 9, 8, 2, 4, Color.white);
        }

        private static void DrawCapsulePill(Texture2D t, int w, int h)
        {
            FillRect(t, 7, 4, 6, 6, new Color(0.92f, 0.32f, 0.48f));
            FillRect(t, 7, 10, 6, 6, Color.white);
            FillRect(t, 6, 5, 1, 10, new Color(0.2f, 0.18f, 0.3f));
            FillRect(t, 13, 5, 1, 10, new Color(0.2f, 0.18f, 0.3f));
        }

        private static void DrawEchoRunestone(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 3, 10, 14, new Color(0.2f, 0.24f, 0.36f));
            FillRect(t, 6, 4, 8, 12, new Color(0.34f, 0.4f, 0.58f));
            DrawDiamondOutline(t, 10, 10, 3, new Color(0.55f, 0.95f, 1f));
            SetPixelSafe(t, 10, 10, Color.white);
        }

        private static void DrawDarknessVignette(Texture2D t, int w, int h)
        {
            Vector2 c = new Vector2(w * 0.5f, h * 0.5f);
            float maxR = w * 0.52f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), c) / maxR;
                    float alpha = Mathf.Clamp01((dist - 0.34f) / 0.66f);
                    alpha = alpha * alpha;
                    t.SetPixel(x, y, new Color(0.02f, 0.02f, 0.06f, alpha));
                }
            }
        }

        private static void DrawUICardFrame(Texture2D t, int w, int h)
        {
            FillRect(t, 0, 0, w, h, new Color(0.06f, 0.07f, 0.14f, 0.95f));
            FillRect(t, 1, 1, w - 2, h - 2, new Color(0.22f, 0.26f, 0.42f, 0.95f));
            FillRect(t, 3, 3, w - 6, h - 6, new Color(0.09f, 0.11f, 0.21f, 0.96f));
            Color gold = new Color(1f, 0.85f, 0.32f, 1f);
            FillRect(t, 0, 0, 4, 4, gold);
            FillRect(t, w - 4, 0, 4, 4, gold);
            FillRect(t, 0, h - 4, 4, 4, gold);
            FillRect(t, w - 4, h - 4, 4, 4, gold);
        }

        private static void DrawRelicCrown(Texture2D t, int w, int h)
        {
            Color g = new Color(1f, 0.84f, 0.24f);
            FillRect(t, 4, 5, 12, 5, g);
            FillRect(t, 4, 10, 2, 5, g);
            FillRect(t, 9, 10, 2, 6, g);
            FillRect(t, 14, 10, 2, 5, g);
            FillRect(t, 9, 7, 2, 2, Color.white);
        }

        private static void DrawRelicBladeFang(Texture2D t, int w, int h)
        {
            DrawLine(t, 5, 4, 15, 16, new Color(0.88f, 0.94f, 1f));
            DrawLine(t, 6, 4, 16, 15, new Color(1f, 0.32f, 0.38f));
            FillRect(t, 4, 3, 4, 4, new Color(0.65f, 0.16f, 0.22f));
        }

        private static void DrawRelicOrbEye(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 10, 7, new Color(0.32f, 0.65f, 0.98f));
            DrawCircle(t, 10, 10, 4, Color.white);
            DrawCircle(t, 10, 10, 2, new Color(0.12f, 0.18f, 0.42f));
        }

        private static void DrawRelicPrism(Texture2D t, int w, int h)
        {
            DrawDiamondFilled(t, 10, 10, 7, new Color(0.42f, 0.88f, 1f));
            DrawDiamondFilled(t, 10, 10, 4, Color.white);
        }

        private static void DrawRelicRingHalo(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 10, 7, new Color(1f, 0.86f, 0.32f));
            DrawCircle(t, 10, 10, 4, new Color(0, 0, 0, 0));
        }

        private static void DrawRelicScrollTome(Texture2D t, int w, int h)
        {
            FillRect(t, 4, 3, 12, 14, new Color(0.24f, 0.14f, 0.38f));
            FillRect(t, 5, 4, 10, 12, new Color(0.42f, 0.24f, 0.66f));
            FillRect(t, 8, 8, 4, 4, new Color(0.75f, 0.95f, 1f));
        }

        private static void DrawRelicMantleCloak(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 4, 10, 11, new Color(0.35f, 0.78f, 1f));
            FillRect(t, 7, 13, 6, 3, Color.white);
        }

        private static void DrawRelicPhialFlask(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 8, 5, new Color(0.42f, 0.92f, 0.72f));
            FillRect(t, 8, 13, 4, 4, new Color(0.75f, 0.95f, 1f));
        }

        private static void DrawRelicSunCore(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 10, 6, new Color(1f, 0.42f, 0.12f));
            DrawCircle(t, 10, 10, 3, new Color(1f, 0.9f, 0.32f));
        }

        private static void DrawRelicPillarScepter(Texture2D t, int w, int h)
        {
            FillRect(t, 9, 3, 2, 12, new Color(0.85f, 0.9f, 1f));
            DrawDiamondFilled(t, 10, 15, 4, new Color(1f, 0.86f, 0.32f));
        }

        private static void DrawRelicCoinSeal(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 10, 6, new Color(0.85f, 0.68f, 0.22f));
            DrawCircle(t, 10, 10, 4, new Color(1f, 0.88f, 0.38f));
            FillRect(t, 9, 8, 2, 4, Color.white);
        }

        private static void DrawRelicSkullMask(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 11, 6, new Color(0.86f, 0.86f, 0.92f));
            FillRect(t, 7, 5, 6, 4, new Color(0.86f, 0.86f, 0.92f));
            FillRect(t, 7, 11, 2, 2, new Color(0.14f, 0.1f, 0.2f));
            FillRect(t, 11, 11, 2, 2, new Color(0.14f, 0.1f, 0.2f));
        }

        private static void DrawBlightCloud(Texture2D t, int w, int h)
        {
            Color outer = new Color(0.26f, 0.54f, 0.22f, 0.55f);
            Color mid = new Color(0.44f, 0.82f, 0.34f, 0.78f);
            Color spore = new Color(0.82f, 1f, 0.45f, 0.95f);
            DrawCircle(t, 12, 14, 9, outer);
            DrawCircle(t, 20, 16, 8, outer);
            DrawCircle(t, 16, 20, 8, outer);
            DrawCircle(t, 13, 15, 6, mid);
            DrawCircle(t, 19, 17, 5, mid);
            FillRect(t, 10, 18, 2, 2, spore);
            FillRect(t, 20, 13, 2, 2, spore);
            FillRect(t, 15, 22, 2, 2, spore);
        }

        private static void DrawSunlitSickle(Texture2D t, int w, int h)
        {
            DrawCircle(t, 10, 10, 7, new Color(1f, 0.48f, 0.12f));
            DrawCircle(t, 12, 9, 5, new Color(0f, 0f, 0f, 0f));
            DrawCircle(t, 8, 12, 3, new Color(1f, 0.88f, 0.35f));
            DrawLine(t, 4, 4, 10, 10, new Color(0.82f, 0.56f, 0.22f));
        }

        private static void DrawSacrificePad(Texture2D t, int w, int h)
        {
            FillRect(t, 3, 3, w - 6, h - 6, new Color(0.24f, 0.1f, 0.14f));
            FillRect(t, 5, 5, w - 10, h - 10, new Color(0.38f, 0.16f, 0.22f));
            DrawDiamondOutline(t, w / 2, h / 2, 8, new Color(0.95f, 0.28f, 0.38f));
            DrawCircle(t, w / 2, h / 2, 3, new Color(1f, 0.68f, 0.72f));
        }

        private static void DrawGodPactAltar(Texture2D t, int w, int h)
        {
            FillRect(t, 6, 3, w - 12, 5, new Color(0.18f, 0.08f, 0.14f));
            FillRect(t, 8, 8, w - 16, 11, new Color(0.32f, 0.12f, 0.22f));
            FillRect(t, 6, 19, 4, 7, new Color(0.62f, 0.18f, 0.28f));
            FillRect(t, w - 10, 19, 4, 7, new Color(0.62f, 0.18f, 0.28f));
            DrawCircle(t, w / 2, 21, 4, new Color(1f, 0.3f, 0.38f));
            FillRect(t, w / 2 - 1, 20, 2, 2, Color.white);
        }

        private static void DrawChallengeAltar(Texture2D t, int w, int h)
        {
            FillRect(t, 7, 3, w - 14, 5, new Color(0.26f, 0.24f, 0.36f));
            FillRect(t, 10, 8, w - 20, 14, new Color(0.45f, 0.48f, 0.62f));
            DrawLine(t, 9, 14, w - 10, 25, new Color(1f, 0.85f, 0.3f));
            DrawLine(t, w - 10, 14, 9, 25, new Color(1f, 0.85f, 0.3f));
            FillRect(t, w / 2 - 2, 18, 4, 4, Color.white);
        }

        private static void DrawBossRushAltar(Texture2D t, int w, int h)
        {
            FillRect(t, 5, 3, w - 10, 8, new Color(0.24f, 0.12f, 0.18f));
            FillRect(t, 7, 11, w - 14, 6, new Color(0.48f, 0.2f, 0.26f));
            DrawCircle(t, w / 2, 22, 7, new Color(1f, 0.34f, 0.14f));
            DrawCircle(t, w / 2, 23, 4, new Color(1f, 0.88f, 0.32f));
        }

        private static void DrawAngelStatue(Texture2D t, int w, int h)
        {
            DrawEllipse(t, w / 2 - 9, 20, 5, 8, new Color(0.74f, 0.84f, 0.96f));
            DrawEllipse(t, w / 2 + 9, 20, 5, 8, new Color(0.74f, 0.84f, 0.96f));
            FillRect(t, 10, 3, 12, 19, new Color(0.82f, 0.88f, 0.98f));
            DrawCircle(t, w / 2, 25, 5, new Color(0.92f, 0.96f, 1f));
            DrawCircle(t, w / 2, 32, 4, new Color(1f, 0.88f, 0.36f));
            DrawCircle(t, w / 2, 32, 2, new Color(0f, 0f, 0f, 0f));
        }

        private static void DrawMinibossEcho(Texture2D t, int w, int h)
        {
            int cx = w / 2, cy = h / 2;
            DrawEllipse(t, cx, 5, 10, 3, new Color(0.05f, 0.04f, 0.12f, 0.65f));
            DrawDiamondFilled(t, cx, cy, 13, new Color(0.28f, 0.1f, 0.44f));
            DrawDiamondFilled(t, cx, cy, 9, new Color(0.56f, 0.24f, 0.78f));
            FillRect(t, cx - 5, cy + 10, 2, 5, new Color(1f, 0.82f, 0.25f));
            FillRect(t, cx - 1, cy + 11, 2, 6, new Color(1f, 0.82f, 0.25f));
            FillRect(t, cx + 3, cy + 10, 2, 5, new Color(1f, 0.82f, 0.25f));
            FillRect(t, cx - 5, cy, 3, 3, new Color(1f, 0.32f, 0.45f));
            FillRect(t, cx + 2, cy, 3, 3, new Color(1f, 0.32f, 0.45f));
            FillRect(t, cx - 1, cy + 4, 2, 2, Color.white);
        }

        private static void DrawCardFrame(Texture2D t, int w, int h, Color accent, CardGlyph glyph)
        {
            FillRect(t, 2, 1, w - 4, h - 2, new Color(0.12f, 0.1f, 0.2f));
            FillRect(t, 3, 2, w - 6, h - 4, new Color(0.2f, 0.18f, 0.34f));
            FillRect(t, 4, 3, w - 8, h - 6, new Color(0.08f, 0.08f, 0.16f));
            FillRect(t, 2, 1, 3, 3, new Color(1f, 0.85f, 0.3f));
            FillRect(t, w - 5, 1, 3, 3, new Color(1f, 0.85f, 0.3f));
            FillRect(t, 2, h - 4, 3, 3, new Color(1f, 0.85f, 0.3f));
            FillRect(t, w - 5, h - 4, 3, 3, new Color(1f, 0.85f, 0.3f));

            int cx = w / 2, cy = h / 2;
            switch (glyph)
            {
                case CardGlyph.Star:
                    DrawLine(t, cx, 7, cx, h - 8, accent);
                    DrawLine(t, 7, cy, w - 8, cy, accent);
                    DrawCircle(t, cx, cy, 4, Color.white);
                    break;
                case CardGlyph.Sun:
                    DrawCircle(t, cx, cy, 6, accent);
                    DrawCircle(t, cx, cy, 3, Color.white);
                    break;
                case CardGlyph.Prism:
                    DrawDiamondFilled(t, cx, cy, 7, accent);
                    DrawDiamondFilled(t, cx, cy, 3, Color.white);
                    break;
                case CardGlyph.Lance:
                    DrawLine(t, 7, 7, w - 8, h - 8, accent);
                    DrawLine(t, 8, 7, w - 7, h - 8, Color.white);
                    break;
                case CardGlyph.Ring:
                    DrawCircle(t, cx, cy, 7, accent);
                    DrawCircle(t, cx, cy, 4, new Color(0.08f, 0.08f, 0.16f));
                    DrawCircle(t, cx, cy, 2, Color.white);
                    break;
                case CardGlyph.Pillar:
                    FillRect(t, cx - 3, 6, 6, h - 12, accent);
                    FillRect(t, cx - 1, 6, 2, h - 12, Color.white);
                    break;
                case CardGlyph.Nova:
                    DrawDiamondOutline(t, cx, cy, 8, accent);
                    DrawCircle(t, cx, cy, 4, Color.white);
                    break;
                case CardGlyph.Orb:
                    DrawCircle(t, cx, cy, 6, accent);
                    FillRect(t, cx + 2, cy + 4, 3, 4, new Color(1f, 0.85f, 0.3f));
                    break;
            }
        }

        private static void DrawCircle(Texture2D t, int cx, int cy, int r, Color c)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if (x >= 0 && x < t.width && y >= 0 && y < t.height && (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                        t.SetPixel(x, y, c);
        }

        private static void DrawEllipse(Texture2D t, int cx, int cy, int rx, int ry, Color c)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
                for (int x = cx - rx; x <= cx + rx; x++)
                {
                    float nx = (x - cx) / (float)Mathf.Max(1, rx);
                    float ny = (y - cy) / (float)Mathf.Max(1, ry);
                    if (nx * nx + ny * ny <= 1f) SetPixelSafe(t, x, y, c);
                }
        }

        private static void DrawDiamondFilled(Texture2D t, int cx, int cy, int r, Color c)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if (Mathf.Abs(x - cx) + Mathf.Abs(y - cy) <= r) SetPixelSafe(t, x, y, c);
        }

        private static void DrawDiamondOutline(Texture2D t, int cx, int cy, int r, Color c)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if (Mathf.Abs(Mathf.Abs(x - cx) + Mathf.Abs(y - cy) - r) <= 0) SetPixelSafe(t, x, y, c);
        }

        private static void DrawLine(Texture2D t, int x0, int y0, int x1, int y1, Color c)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            if (steps == 0) { SetPixelSafe(t, x0, y0, c); return; }
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                SetPixelSafe(t, Mathf.RoundToInt(Mathf.Lerp(x0, x1, u)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, u)), c);
            }
        }

        private static void FillRect(Texture2D t, int x0, int y0, int rw, int rh, Color c)
        {
            for (int y = y0; y < y0 + rh; y++)
                for (int x = x0; x < x0 + rw; x++)
                    SetPixelSafe(t, x, y, c);
        }

        private static void SetPixelSafe(Texture2D t, int x, int y, Color c)
        {
            if (x >= 0 && x < t.width && y >= 0 && y < t.height) t.SetPixel(x, y, c);
        }
    }
}
#endif
