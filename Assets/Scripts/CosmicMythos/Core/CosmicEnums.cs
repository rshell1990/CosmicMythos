using System;
using UnityEngine;

namespace CosmicMythos
{
    public enum GodAspect
    {
        None,
        Life,
        Death,
        Elements,
        Fate,
        Dreams
    }

    public enum RoomType
    {
        Start,
        Standard,
        Miniboss,   // 2 per floor -> drops mandatory 3-Hymn Draft Chest
        Relic,      // 1 per floor -> passive/active Relic room
        Shop,       // 1 per floor -> sells Relics/Pixies/Consumables + Floor 2+ Forge
        Prayer,     // 1 per floor -> sacrifice HP for a God-weighted Blessing
        Boss,       // 1 per floor -> drops Hymn Draft + Relic + Ascension Portal
        Secret,     // 2 per floor -> hidden behind cracked walls opened via Shatter Sparks
        Sanctum,    // Planetarium-style cosmic chamber on Floor 2+ -> free unlocked Relic + Soul Fire
        Curse,      // Isaac-style Curse Room -> thorn doorway damage in/out for Crimson Pact Chests & Void Ash
        Arcade      // Isaac-style Arcade Room (even floors w/ 5+ Dust) -> Slot Machine, Blood Bank, Oracle & Beggars
    }

    public enum HymnCastStyle
    {
        Projectiles,
        PillarBeam,   // Brimstone-style piercing laser ray(s)
        RadialNova,   // Close-quarters shockwave ring around player
        ExplosiveOrb  // Dr. Fetus / Ipecac-style explosive Shatter Orb(s)
    }

    [Serializable]
    public struct GodDevotionGrant
    {
        public GodAspect god;
        public int amount;
    }
}
