using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    [CreateAssetMenu(fileName = "NewRelic", menuName = "Cosmos/Relic Item")]
    public class EmotionItemData : ScriptableObject
    {
        public enum ItemPool { VoidDust, SolarRage, WeepingStar, ElementalChoir, CursedMemory }

        [Header("Lore & UI")]
        public string itemName;
        [TextArea] public string loreDescription;
        public Sprite icon;
        public ItemPool pool = ItemPool.VoidDust;

        [Header("Stat Modifiers")]
        public float powerBonus = 0f;
        public float powerMultiplier = 1f;
        public float cadenceBonus = 0f;
        public float velocityBonus = 0f;
        public float reachBonus = 0f;
        public float moveSpeedBonus = 0f;
        public float agilityBonus = 0f;
        public int bonusCharges = 0;
        public int chargedMultishotBonus = 0;
        public int extraProjectiles = 0;
        public int splitGenerationBonus = 0; // Chapter 1: 2 -> 4 -> 8 -> 16 -> 32
        public int extraPixieSlots = 0;

        [Header("Health & Soul Fire")]
        public float soulFireOnPickup = 0f;
        public float maxSoulFireBonus = 0f;
        public bool grantsRoomShieldMantle = false;

        [Header("Familiars (Orbital & Trailing Shooter)")]
        public bool grantsOrbitalFamiliar = false;
        public GameObject orbitalFamiliarPrefab;
        public bool grantsShootingFamiliar = false;
        public GameObject shootingFamiliarPrefab;

        [Header("Behavioral Synergy Modules")]
        public List<ProjectileBehaviorModule> behaviorModules = new List<ProjectileBehaviorModule>();
    }
}
