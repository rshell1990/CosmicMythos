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
        public float fortuneBonus = 0f;

        [Header("Health & Soul Fire")]
        public float maxHealthBonus = 0f;
        public float healOnPickup = 0f;
        public float soulFireOnPickup = 0f;
        public float maxSoulFireBonus = 0f;
        public float voidAshOnPickup = 0f;
        public bool grantsRoomShieldMantle = false;
        public bool grantsEnemyHealthBars = false;
        public bool grantsBonusChoicePedestal = false;
        public bool grantsFullMapReveal = false;
        public bool grantsFullLifeDamageBonus = false;
        public bool grantsShopDiscount = false;
        public bool grantsDoubleActiveCharge = false;
        public bool grantsLowHealthSoulShield = false;
        public bool grantsDoublePickupYield = false;
        public bool grantsPositiveCapsules = false;
        public bool grantsShopRestock = false;
        public bool grantsLowHpRage = false;
        public bool grantsDustPowerScaling = false;
        public bool grantsDashRamming = false;
        public bool grantsSecretRoomSense = false;
        public int extraLives = 0;
        public int sparksOnPickup = 0;
        public int keysOnPickup = 0;

        [Header("Familiars (Orbital, Trailing Shooter & Swarm)")]
        public bool grantsOrbitalFamiliar = false;
        public GameObject orbitalFamiliarPrefab;
        public bool grantsShootingFamiliar = false;
        public GameObject shootingFamiliarPrefab;
        public bool grantsFamiliarEmpower = false;
        public int wispsOnPickup = 0;
        public GameObject bonusWispPrefab;

        [Header("Behavioral Synergy Modules")]
        public List<ProjectileBehaviorModule> behaviorModules = new List<ProjectileBehaviorModule>();
    }
}
