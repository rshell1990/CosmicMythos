using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    [CreateAssetMenu(fileName = "NewHymn", menuName = "Cosmos/Hymn Attack")]
    public class HymnAttackData : ScriptableObject
    {
        [Header("Identity & Upgrade State")]
        public string hymnName;
        [TextArea] public string description;
        public Sprite cardArt;
        public HymnAttackData upgradedVersion; // Assigned for Floor 2+ Shop Forge upgrades

        [Header("Devotion (Non-Starter Attacks)")]
        public List<GodDevotionGrant> devotionGrants = new List<GodDevotionGrant>();

        [Header("Combat Scaling")]
        [Tooltip("Multiplies player's flat Power stat")]
        public float powerMultiplier = 1.0f;
        [Tooltip("Base Cadence delay before next cast (seconds)")]
        public float baseRecastDelay = 0.45f;
        public float velocityMultiplier = 1.0f;
        public float reachMultiplier = 1.0f;
        public int baseProjectilesPerCast = 1;
        public float spreadAngle = 12f;

        [Header("Charge System (0 = Uncharged / Unlimited)")]
        public int maxCharges = 0;
        public float chargeRechargeTime = 1.5f;

        [Header("Cast Style & Visuals")]
        public HymnCastStyle castStyle = HymnCastStyle.Projectiles;
        public Color beamTint = new Color(1f, 0.86f, 0.32f, 0.92f);

        [Header("2D Projectile Prefab")]
        public GameObject projectilePrefab;
    }
}
