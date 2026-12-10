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
        EternalDiceReroll      // Isaac D6: rerolls Relic & Shop pedestals in the current chamber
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
    }
}
