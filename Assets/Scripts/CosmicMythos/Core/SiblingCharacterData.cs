using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Defines one of the 5 playable Siblings (Death, Life, Elements, Fate, Dreams)
    /// with Isaac-style distinct starting HP, Soul Fire, stats, Hymns, and Relics.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSiblingCharacter", menuName = "Cosmos/Sibling Character")]
    public class SiblingCharacterData : ScriptableObject
    {
        [Header("Identity")]
        public string siblingName = "Death";
        public GodAspect aspect = GodAspect.Death;
        [TextArea] public string loreTagline = "The First Tear — weaves starlight constellations.";
        public Sprite characterSprite;
        public Color characterTint = Color.white;

        [Header("Starting Health")]
        public float startingMaxHealth = 100f;
        public float startingSoulFire = 25f;

        [Header("Base Stats")]
        public float basePower = 24f;
        public float baseCadence = 1.0f;
        public float baseVelocity = 16f;
        public float baseReach = 10f;
        public float baseMoveSpeed = 7.5f;
        public float baseAgility = 1.0f;
        public int baseBonusCharges = 0;

        [Header("Starting Loadout")]
        public HymnAttackData starterHymn;
        public List<HymnAttackData> extraStartingHymns = new List<HymnAttackData>();
        public List<EmotionItemData> startingRelics = new List<EmotionItemData>();
        public PixieData startingPixie;
        public ActiveRelicData startingActiveRelic;
        public EchoConsumableData startingEcho;
    }
}
