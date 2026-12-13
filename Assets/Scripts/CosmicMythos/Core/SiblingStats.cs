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
        public float baseFortune = 0f;         // Isaac Luck stat: boosts crits and drop quality

        [Header("Run Capsule Bonuses (Pills)")]
        public float capsulePowerBonus = 0f;
        public float capsuleCadenceBonus = 0f;
        public float capsuleMoveSpeedBonus = 0f;
        public float capsuleReachBonus = 0f;
        public float capsuleFortuneBonus = 0f;

        // Aggregated Runtime Stats
        public float Power { get; private set; }
        public float Cadence { get; private set; }
        public float Velocity { get; private set; }
        public float Reach { get; private set; }
        public float MoveSpeed { get; private set; }
        public float Agility { get; private set; }
        public float Fortune { get; private set; }
        public int BonusCharges { get; private set; }
        public int ChargedMultishot { get; private set; }
        public int ExtraProjectiles { get; private set; }
        public int SplitGenerations { get; private set; }
        public bool IsCrownActive { get; private set; }
        public bool IsBabylonRageActive { get; private set; }

        // Derived Dash Properties from Agility
        public float DashSpeed => 18f * Mathf.Sqrt(Mathf.Max(0.25f, Agility));
        public float DashDuration => 0.16f * Mathf.Sqrt(Mathf.Max(0.25f, Agility));
        public float DashIFrames => 0.22f * Mathf.Max(0.25f, Agility);

        public event Action OnStatsRecalculated;

        private SiblingInventory _inventory;
        private PixieHolder _pixieHolder;
        private CosmicHealth _health;
        private RunCurrencyWallet _wallet;

        private void Awake()
        {
            _inventory = GetComponent<SiblingInventory>();
            _pixieHolder = GetComponent<PixieHolder>();
            _health = GetComponent<CosmicHealth>();
            _wallet = GetComponent<RunCurrencyWallet>();
            RecalculateStats();
        }

        private void OnEnable()
        {
            if (_health != null) _health.onHealthChanged.AddListener(OnHealthChanged);
            if (_wallet != null) _wallet.OnCurrencyChanged += OnWalletChanged;
        }

        private void OnDisable()
        {
            if (_health != null) _health.onHealthChanged.RemoveListener(OnHealthChanged);
            if (_wallet != null) _wallet.OnCurrencyChanged -= OnWalletChanged;
        }

        private void OnHealthChanged(float current, float max)
        {
            if (_inventory != null && (_inventory.HasFullLifePowerCrown || _inventory.HasLowHpRage))
            {
                RecalculateStats();
            }
        }

        private void OnWalletChanged()
        {
            if (_inventory != null && _inventory.HasDustPowerScaling)
            {
                RecalculateStats();
            }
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
            float fortune = baseFortune;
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
                    fortune += item.fortuneBonus;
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
                    fortune += blessing.fortuneBonus;
                    bonusCharges += blessing.bonusCharges;
                    chargedMultishot += blessing.chargedMultishotBonus;
                    extraProjectiles += blessing.extraProjectiles;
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
                    fortune += pixie.fortuneBonus;
                }
            }

            flatPower += capsulePowerBonus;
            cadence += capsuleCadenceBonus;
            reach += capsuleReachBonus;
            moveSpeed += capsuleMoveSpeedBonus;
            fortune += capsuleFortuneBonus;

            IsCrownActive = _inventory != null
                && _inventory.HasFullLifePowerCrown
                && _health != null
                && _health.currentHealth >= _health.maxHealth - 0.5f;
            if (IsCrownActive)
            {
                powerMult *= 1.65f;
            }

            IsBabylonRageActive = _inventory != null
                && _inventory.HasLowHpRage
                && _health != null
                && _health.currentHealth <= Mathf.Max(30f, _health.maxHealth * 0.34f);
            if (IsBabylonRageActive)
            {
                flatPower += 6f;
                powerMult *= 1.25f;
                moveSpeed += 1.5f;
            }

            if (_inventory != null && _inventory.HasDustPowerScaling && _wallet != null)
            {
                flatPower += _wallet.cosmicDust * 0.25f;
            }

            Power = Mathf.Max(1f, flatPower * powerMult);
            Cadence = Mathf.Max(0.25f, cadence);
            Velocity = Mathf.Max(2f, velocity);
            Reach = Mathf.Max(1.5f, reach);
            MoveSpeed = Mathf.Max(1.5f, moveSpeed);
            Agility = Mathf.Max(0.25f, agility);
            Fortune = fortune;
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
            capsuleFortuneBonus = 0f;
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
