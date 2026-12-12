using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    public enum ActiveChargeMode { RoomClears, SecondsCooldown }

    public enum ActiveRelicEffect
    {
        The5thPillarBeam,      // Fires a piercing golden pillar beam along 2D aim direction
        SymphonyOfDestruction, // Deals room-wide elemental damage around player
        MothersEmbraceHeal,    // Restores HP and grants temporary invulnerability
        VoidBlink,             // Blinks forward along aim direction and bursts on arrival
        ShatterVolley,         // Deals close-range radial shatter burst
        EternalDiceReroll,     // Isaac D6: rerolls Relic & Shop pedestals in the current chamber
        SwarmConjure,          // Isaac Guppy's Head: conjures homing Cosmic Wisps
        VoidGrimoire,          // Isaac Necronomicon: unleashes obsidian room-wide damage wave
        SoulConverter,         // Isaac Converter: converts 25 Soul Fire into +15 Max Base Life
        CosmicD20PickupReroll, // Isaac D20: rerolls loose floor pickups in the room into random drops/chests
        AstralAegisShield      // Isaac Book of Shadows / Chariot: 5.5s full invulnerability + contact aura
    }

    [CreateAssetMenu(fileName = "NewActiveRelic", menuName = "Cosmos/Active Relic")]
    public class ActiveRelicData : ScriptableObject
    {
        [Header("Relic Identity")]
        public string relicName;
        [TextArea] public string description;
        public Sprite icon;
        public GameObject worldPickupPrefab;

        [Header("Charge / Cooldown Rules")]
        public ActiveChargeMode chargeMode = ActiveChargeMode.RoomClears;
        [Tooltip("Rooms needed if RoomClears, or seconds if SecondsCooldown")]
        public float maxChargeRequirement = 3f;

        [Header("Effect Parameters")]
        public ActiveRelicEffect effectType = ActiveRelicEffect.The5thPillarBeam;
        public float effectPower = 45f;
        public float effectRadius = 6f;
        public GameObject effectVFXPrefab;
        public GameObject summonPrefab;
        public List<GameObject> d20PickupPool = new List<GameObject>();
    }
}
