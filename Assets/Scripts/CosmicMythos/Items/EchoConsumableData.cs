using UnityEngine;

namespace CosmicMythos
{
    public enum EchoEffectType
    {
        EchoOfLoneliness,    // Teleport directly to the Boss Room
        EchoOfThe32ndCut,    // Split all active player projectiles in the room into 2 shards
        EchoOfFirstTear,     // Spawn a 2D ring of Star Nodes around the player
        EchoOfReverence,     // Refill all Hymn charges
        EchoOfMothersHeart,  // Restore HP and drop Cosmic Dust
        EchoOfSoulFire,      // Grant Soul Fire shield health
        EchoOfPerthro,       // Isaac Perthro Rune: reroll unclaimed Relic & Shop pedestals in current room
        EchoOfTheSun,        // Isaac The Sun: full heal, reveal full floor map, and blast nearby enemies
        EchoOfTheHermit,     // Isaac The Hermit: teleport to the Shop room
        EchoOfDoubleDust,    // Isaac 2 of Diamonds: double held Cosmic Dust (min +10) & +1 Astral Key
        EchoOfTheJoker       // Isaac Joker: teleport directly to the Prayer / God Pact Room
    }

    [CreateAssetMenu(fileName = "NewEchoConsumable", menuName = "Cosmos/Echo Consumable")]
    public class EchoConsumableData : ScriptableObject
    {
        [Header("Echo Identity")]
        public string echoName;
        [TextArea] public string loreEffectText;
        public Sprite icon;
        public EchoEffectType effectType;

        [Header("Effect Parameters")]
        public float numericValue = 50f;
        public GameObject spawnPrefab;
    }
}
