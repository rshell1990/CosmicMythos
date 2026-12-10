using System;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Unified Sibling stat sheet aggregating base values with Relics, God Blessings, and Pixies.
    /// Ensures Velocity increases travel speed without artificially extending Reach.
    /// </summary>
    public class SiblingStats : MonoBehaviour
    {
        [Header("Base Combat Stats")]
        public float basePower = 10f;          // Single flat base damage multiplied by each Hymn's multiplier
        public float baseCadence = 1.0f;       // Recast speed multiplier
        public float baseVelocity = 16f;       // Projectile travel speed (2D units/sec)
        public float baseReach = 10f;          // Exact max travel distance in 2D units
        public float baseMoveSpeed = 7.5f;

        [Header("Base Charge, Split & Dash Modifiers")]
        public int baseBonusCharges = 0;
        public int baseChargedMultishot = 0;
        public float baseAgility = 1.0f;       // Unified dash speed, distance, and i-frames

        [Header("Run Capsule Bonuses (Pills)")]
        public float capsulePowerBonus = 0f;
        public float capsuleCadenceBonus = 0f;
        public float capsuleMoveSpeedBonus = 0f;
        public float capsuleReachBonus = 0f;

        // Aggregated Runtime Stats
        public float Power { get; private set; }
        public float Cadence { get; private set; }
        public float Velocity { get; private set; }
        public float Reach { get; private set; }
        public float MoveSpeed { get; private set; }
        public float Agility { get; private set; }
        public int BonusCharges { get; private set; }
        public int ChargedMultishot { get; private set; }
        public int ExtraProjectiles { get; private set; }
        public int SplitGenerations { get; private set; }

        // Derived Dash Properties from Agility
        public float DashSpeed => 18f * Mathf.Sqrt(Mathf.Max(0.25f, Agility));
        public float DashDuration => 0.16f * Mathf.Sqrt(Mathf.Max(0.25f, Agility));
        public float DashIFrames => 0.22f * Mathf.Max(0.25f, Agility);

        public event Action OnStatsRecalculated;

        private SiblingInventory _inventory;
        private PixieHolder _pixieHolder;

        private void Awake()
        {
            _inventory = GetComponent<SiblingInventory>();
            _pixieHolder = GetComponent<PixieHolder>();
            RecalculateStats();
        }

        public void RecalculateStats()
        {
            float flatPower = basePower;
            float powerMult = 1f;
            float cadence = baseCadence;
            float velocity = baseVelocity;
            float reach = baseReach;
            float moveSpeed = baseMoveSpeed;
            float agility = baseAgility;
            int bonusCharges = baseBonusCharges;
            int chargedMultishot = baseChargedMultishot;
            int extraProjectiles = 0;
            int splitGenerations = 0;

            if (_inventory != null)
            {
                foreach (EmotionItemData item in _inventory.collectedRelics)
                {
                    if (item == null) continue;
                    flatPower += item.powerBonus;
                    powerMult *= item.powerMultiplier;
                    cadence += item.cadenceBonus;
                    velocity += item.velocityBonus;
                    reach += item.reachBonus;
                    moveSpeed += item.moveSpeedBonus;
                    agility += item.agilityBonus;
                    bonusCharges += item.bonusCharges;
                    chargedMultishot += item.chargedMultishotBonus;
                    extraProjectiles += item.extraProjectiles;
                    splitGenerations += item.splitGenerationBonus;
                }

                foreach (GodBlessingData blessing in _inventory.grantedBlessings)
                {
                    if (blessing == null) continue;
                    flatPower += blessing.flatPowerBonus;
                    cadence *= blessing.cadenceMultiplier;
                    velocity += blessing.velocityBonus;
                    reach += blessing.reachBonus;
                    agility += blessing.agilityBonus;
                    bonusCharges += blessing.bonusCharges;
                    chargedMultishot += blessing.chargedMultishotBonus;
                }
            }

            if (_pixieHolder != null)
            {
                foreach (PixieData pixie in _pixieHolder.equippedPixies)
                {
                    if (pixie == null) continue;
                    flatPower += pixie.powerBonus;
                    cadence += pixie.cadenceBonus;
                    moveSpeed += pixie.moveSpeedBonus;
                    reach += pixie.reachBonus;
                }
            }

            flatPower += capsulePowerBonus;
            cadence += capsuleCadenceBonus;
            reach += capsuleReachBonus;
            moveSpeed += capsuleMoveSpeedBonus;

            Power = Mathf.Max(1f, flatPower * powerMult);
            Cadence = Mathf.Max(0.25f, cadence);
            Velocity = Mathf.Max(2f, velocity);
            Reach = Mathf.Max(1.5f, reach);
            MoveSpeed = Mathf.Max(1.5f, moveSpeed);
            Agility = Mathf.Max(0.25f, agility);
            BonusCharges = Mathf.Max(0, bonusCharges);
            ChargedMultishot = Mathf.Max(0, chargedMultishot);
            ExtraProjectiles = Mathf.Max(0, extraProjectiles);
            SplitGenerations = Mathf.Clamp(splitGenerations, 0, 5); // Caps at 32 pieces (2^5)

            OnStatsRecalculated?.Invoke();
        }

        public void ResetCapsuleBonuses()
        {
            capsulePowerBonus = 0f;
            capsuleCadenceBonus = 0f;
            capsuleMoveSpeedBonus = 0f;
            capsuleReachBonus = 0f;
            RecalculateStats();
        }

        /// <summary>
        /// Computes exact projectile lifetime so Velocity makes shots arrive faster without extending Reach.
        /// </summary>
        public float CalculateProjectileLifetime(HymnAttackData hymn)
        {
            float effectiveReach = Reach * (hymn != null ? hymn.reachMultiplier : 1f);
            float effectiveVelocity = Mathf.Max(1f, Velocity * (hymn != null ? hymn.velocityMultiplier : 1f));
            return effectiveReach / effectiveVelocity;
        }
    }
}
