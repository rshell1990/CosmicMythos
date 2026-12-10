using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    [CreateAssetMenu(fileName = "NewGodBlessing", menuName = "Cosmos/God Blessing")]
    public class GodBlessingData : ScriptableObject
    {
        [Header("God Alignment & Lore")]
        public string blessingName;
        public GodAspect patronGod = GodAspect.Life;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Strong Blessing Stat Bonuses")]
        public float flatPowerBonus = 0f;
        public float cadenceMultiplier = 1.0f;
        public float velocityBonus = 0f;
        public float reachBonus = 0f;
        public float agilityBonus = 0f;
        public int bonusCharges = 0;
        public int chargedMultishotBonus = 0;

        [Header("Health & Soul Fire")]
        public float soulFireGranted = 0f;

        [Header("Optional Projectile Behavior")]
        public List<ProjectileBehaviorModule> grantedModules = new List<ProjectileBehaviorModule>();
    }
}
