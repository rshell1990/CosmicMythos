using System;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Stores collected passive Relics and granted God Blessings, recomputing active modules
    /// and SiblingStats whenever an item or blessing is acquired.
    /// </summary>
    public class SiblingInventory : MonoBehaviour
    {
        [Header("Collected Relics & Blessings")]
        public List<EmotionItemData> collectedRelics = new List<EmotionItemData>();
        public List<GodBlessingData> grantedBlessings = new List<GodBlessingData>();

        public List<ProjectileBehaviorModule> ActiveModules { get; private set; } = new List<ProjectileBehaviorModule>();
        public bool HasRoomShieldMantle { get; private set; }
        public bool HasFamiliarEmpower { get; private set; }
        public bool HasFullMapReveal { get; private set; }
        public bool HasFullLifePowerCrown { get; private set; }
        public bool HasDoubleActiveCharge { get; private set; }
        public bool HasLowHealthSoulShield { get; private set; }
        public bool HasLowHpRage { get; private set; }
        public bool HasDustPowerScaling { get; private set; }
        public bool HasDashRamming { get; private set; }
        public bool HasSecretRoomSense { get; private set; }
        public int ExtraLivesRemaining { get; private set; }
        public static bool ShowAllEnemyHealthBars { get; private set; }
        public static bool HasBonusChoiceActive { get; private set; }
        public static bool HasShopDiscountActive { get; private set; }
        public static bool HasDoublePickupYield { get; private set; }
        public static bool HasPositiveCapsules { get; private set; }
        public static bool HasShopRestock { get; private set; }

        private bool _scapularUsedThisRoom;

        public static bool IsFamiliarEmpowered(Transform owner)
        {
            return owner != null && owner.TryGetComponent(out SiblingInventory inv) && inv.HasFamiliarEmpower;
        }

        public event Action OnInventoryChanged;

        private SiblingStats _stats;
        private PixieHolder _pixieHolder;
        private CosmicHealth _health;
        private readonly List<OrbitalFamiliar2D> _spawnedOrbitals = new List<OrbitalFamiliar2D>();
        private readonly List<ShootingFamiliar2D> _spawnedShooters = new List<ShootingFamiliar2D>();

        private void Awake()
        {
            _stats = GetComponent<SiblingStats>();
            _pixieHolder = GetComponent<PixieHolder>();
            _health = GetComponent<CosmicHealth>();
            RebuildModulesAndStats();
        }

        public bool HasRelic(EmotionItemData relic) => relic != null && collectedRelics.Contains(relic);

        public void AddRelic(EmotionItemData newRelic)
        {
            if (newRelic == null) return;
            collectedRelics.Add(newRelic);

            if (newRelic.extraPixieSlots > 0 && _pixieHolder != null)
            {
                _pixieHolder.ExpandPixieCapacity(newRelic.extraPixieSlots);
            }

            if (_health != null)
            {
                if (newRelic.maxHealthBonus != 0f)
                {
                    _health.IncreaseMaxHealth(newRelic.maxHealthBonus, healBonusAmount: true);
                }
                if (newRelic.healOnPickup > 0f)
                {
                    _health.Heal(newRelic.healOnPickup);
                }
                if (newRelic.maxSoulFireBonus != 0f)
                {
                    _health.IncreaseMaxSoulFire(newRelic.maxSoulFireBonus);
                }
                if (newRelic.soulFireOnPickup > 0f)
                {
                    _health.AddSoulFire(newRelic.soulFireOnPickup);
                }
                if (newRelic.voidAshOnPickup > 0f)
                {
                    _health.AddVoidAsh(newRelic.voidAshOnPickup);
                }
            }

            if (newRelic.grantsOrbitalFamiliar && newRelic.orbitalFamiliarPrefab != null)
            {
                SpawnOrbitalFamiliar(newRelic.orbitalFamiliarPrefab);
            }

            if (newRelic.grantsShootingFamiliar && newRelic.shootingFamiliarPrefab != null)
            {
                SpawnShootingFamiliar(newRelic.shootingFamiliarPrefab);
            }

            if (newRelic.wispsOnPickup > 0 && newRelic.bonusWispPrefab != null)
            {
                CosmicWispMinion2D.SpawnSwarm(newRelic.bonusWispPrefab, transform, transform.position, newRelic.wispsOnPickup);
            }

            if (newRelic.extraLives > 0)
            {
                ExtraLivesRemaining += newRelic.extraLives;
            }

            if ((newRelic.sparksOnPickup > 0 || newRelic.keysOnPickup > 0) && TryGetComponent(out RunCurrencyWallet wallet))
            {
                if (newRelic.sparksOnPickup > 0) wallet.AddShatterSparks(newRelic.sparksOnPickup);
                if (newRelic.keysOnPickup > 0) wallet.AddKeys(newRelic.keysOnPickup);
            }

            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();

            if (newRelic.grantsFullMapReveal)
            {
                FindFirstObjectByType<CosmicFloorGenerator2D>()?.RevealEntireFloorMap();
            }
            else if (newRelic.grantsSecretRoomSense)
            {
                FindFirstObjectByType<CosmicFloorGenerator2D>()?.RevealSecretRooms();
            }

            CosmicModalUIController.Instance?.ShowPickupBanner(newRelic.itemName, newRelic.loreDescription);
        }

        public bool HasBlessing(GodBlessingData blessing) => blessing != null && grantedBlessings.Contains(blessing);

        public void AddBlessing(GodBlessingData blessing)
        {
            if (blessing == null) return;
            grantedBlessings.Add(blessing);

            if (_health != null)
            {
                if (blessing.maxHealthBonus != 0f)
                {
                    _health.IncreaseMaxHealth(blessing.maxHealthBonus, healBonusAmount: true);
                }
                if (blessing.soulFireGranted > 0f)
                {
                    _health.AddSoulFire(blessing.soulFireGranted);
                }
                if (blessing.voidAshGranted > 0f)
                {
                    _health.AddVoidAsh(blessing.voidAshGranted);
                }
            }

            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();

            CosmicModalUIController.Instance?.ShowPickupBanner(blessing.blessingName, blessing.description);
        }

        public bool TryConsumeExtraLife()
        {
            if (ExtraLivesRemaining <= 0) return false;
            ExtraLivesRemaining--;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public void ResetForNewRun()
        {
            collectedRelics.Clear();
            grantedBlessings.Clear();
            ExtraLivesRemaining = 0;
            _scapularUsedThisRoom = false;
            ClearOrbitals();
            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();
        }

        /// <summary>
        /// Isaac D4 / 1-Pip / 6-Pip Dice effect: rerolls all owned passive Relics into fresh picks.
        /// Preserves collected relic count while cleanly rebuilding familiars, stats, and synergies.
        /// </summary>
        public int RerollOwnedRelics(List<EmotionItemData> relicPool)
        {
            if (relicPool == null || relicPool.Count == 0 || collectedRelics.Count == 0) return 0;

            int count = collectedRelics.Count;
            List<EmotionItemData> available = new List<EmotionItemData>();
            for (int i = 0; i < relicPool.Count; i++)
            {
                if (relicPool[i] != null && !available.Contains(relicPool[i]))
                {
                    available.Add(relicPool[i]);
                }
            }
            if (available.Count == 0) return 0;

            collectedRelics.Clear();
            ClearOrbitals();

            for (int i = 0; i < count; i++)
            {
                List<EmotionItemData> unowned = new List<EmotionItemData>();
                for (int j = 0; j < available.Count; j++)
                {
                    if (!collectedRelics.Contains(available[j]))
                    {
                        unowned.Add(available[j]);
                    }
                }
                List<EmotionItemData> source = unowned.Count > 0 ? unowned : available;
                EmotionItemData picked = source[UnityEngine.Random.Range(0, source.Count)];
                collectedRelics.Add(picked);

                if (picked.grantsOrbitalFamiliar && picked.orbitalFamiliarPrefab != null)
                {
                    SpawnOrbitalFamiliar(picked.orbitalFamiliarPrefab);
                }
                if (picked.grantsShootingFamiliar && picked.shootingFamiliarPrefab != null)
                {
                    SpawnShootingFamiliar(picked.shootingFamiliarPrefab);
                }
                if (picked.extraPixieSlots > 0 && _pixieHolder != null)
                {
                    _pixieHolder.ExpandPixieCapacity(picked.extraPixieSlots);
                }
            }

            RebuildModulesAndStats();
            OnInventoryChanged?.Invoke();
            return count;
        }

        private void SpawnOrbitalFamiliar(GameObject prefab)
        {
            GameObject instance = Instantiate(prefab, transform.position, Quaternion.identity);
            OrbitalFamiliar2D orbital = instance.GetComponent<OrbitalFamiliar2D>();
            if (orbital == null)
            {
                orbital = instance.AddComponent<OrbitalFamiliar2D>();
            }
            _spawnedOrbitals.Add(orbital);

            // Re-space all active orbitals evenly around the player
            float angleStep = 360f / _spawnedOrbitals.Count;
            for (int i = 0; i < _spawnedOrbitals.Count; i++)
            {
                if (_spawnedOrbitals[i] != null)
                {
                    _spawnedOrbitals[i].Initialize(transform, angleStep * i);
                }
            }
        }

        private void ClearOrbitals()
        {
            for (int i = 0; i < _spawnedOrbitals.Count; i++)
            {
                if (_spawnedOrbitals[i] != null)
                {
                    Destroy(_spawnedOrbitals[i].gameObject);
                }
            }
            _spawnedOrbitals.Clear();

            for (int i = 0; i < _spawnedShooters.Count; i++)
            {
                if (_spawnedShooters[i] != null)
                {
                    Destroy(_spawnedShooters[i].gameObject);
                }
            }
            _spawnedShooters.Clear();
        }

        private void SpawnShootingFamiliar(GameObject prefab)
        {
            Transform leader = _spawnedShooters.Count > 0 && _spawnedShooters[_spawnedShooters.Count - 1] != null
                ? _spawnedShooters[_spawnedShooters.Count - 1].transform
                : transform;

            Vector3 spawnPos = leader.position + Vector3.left * 0.7f;
            GameObject instance = Instantiate(prefab, spawnPos, Quaternion.identity);
            ShootingFamiliar2D fam = instance.GetComponent<ShootingFamiliar2D>();
            if (fam == null)
            {
                fam = instance.AddComponent<ShootingFamiliar2D>();
            }
            fam.Initialize(leader, transform);
            _spawnedShooters.Add(fam);
        }

        public void RefreshRoomShieldMantle()
        {
            _scapularUsedThisRoom = false;
            if (HasRoomShieldMantle && _health != null)
            {
                _health.SetMantleShield(true);
            }
        }

        public void TryTriggerScapular(float currentHealth)
        {
            if (!HasLowHealthSoulShield || _scapularUsedThisRoom || _health == null) return;
            if (currentHealth <= 0f || currentHealth > 25f) return;

            _scapularUsedThisRoom = true;
            _health.AddSoulFire(25f);
            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.45f, 0.92f, 1f), 14, 5f, 0.35f, 0.25f);
            CosmicModalUIController.Instance?.ShowPickupBanner("SCAPULAR SALVATION!", "+25 Soul Fire Shield at critical Life!");
        }

        private void RebuildModulesAndStats()
        {
            ActiveModules.Clear();
            HasRoomShieldMantle = false;
            HasFamiliarEmpower = false;
            HasFullMapReveal = false;
            HasFullLifePowerCrown = false;
            HasDoubleActiveCharge = false;
            HasLowHealthSoulShield = false;
            HasLowHpRage = false;
            HasDustPowerScaling = false;
            HasDashRamming = false;
            HasSecretRoomSense = false;
            ShowAllEnemyHealthBars = false;
            HasBonusChoiceActive = false;
            HasShopDiscountActive = false;
            HasDoublePickupYield = false;
            HasPositiveCapsules = false;
            HasShopRestock = false;

            for (int i = 0; i < collectedRelics.Count; i++)
            {
                EmotionItemData item = collectedRelics[i];
                if (item == null) continue;
                if (item.grantsRoomShieldMantle) HasRoomShieldMantle = true;
                if (item.grantsFamiliarEmpower) HasFamiliarEmpower = true;
                if (item.grantsFullMapReveal) HasFullMapReveal = true;
                if (item.grantsFullLifeDamageBonus) HasFullLifePowerCrown = true;
                if (item.grantsDoubleActiveCharge) HasDoubleActiveCharge = true;
                if (item.grantsLowHealthSoulShield) HasLowHealthSoulShield = true;
                if (item.grantsLowHpRage) HasLowHpRage = true;
                if (item.grantsDustPowerScaling) HasDustPowerScaling = true;
                if (item.grantsDashRamming) HasDashRamming = true;
                if (item.grantsSecretRoomSense) HasSecretRoomSense = true;
                if (item.grantsEnemyHealthBars) ShowAllEnemyHealthBars = true;
                if (item.grantsBonusChoicePedestal) HasBonusChoiceActive = true;
                if (item.grantsShopDiscount) HasShopDiscountActive = true;
                if (item.grantsDoublePickupYield) HasDoublePickupYield = true;
                if (item.grantsPositiveCapsules) HasPositiveCapsules = true;
                if (item.grantsShopRestock) HasShopRestock = true;
                if (item.behaviorModules == null) continue;

                for (int m = 0; m < item.behaviorModules.Count; m++)
                {
                    ProjectileBehaviorModule mod = item.behaviorModules[m];
                    if (mod != null && !ActiveModules.Contains(mod))
                    {
                        ActiveModules.Add(mod);
                    }
                }
            }

            for (int i = 0; i < grantedBlessings.Count; i++)
            {
                GodBlessingData blessing = grantedBlessings[i];
                if (blessing == null || blessing.grantedModules == null) continue;

                for (int m = 0; m < blessing.grantedModules.Count; m++)
                {
                    ProjectileBehaviorModule mod = blessing.grantedModules[m];
                    if (mod != null && !ActiveModules.Contains(mod))
                    {
                        ActiveModules.Add(mod);
                    }
                }
            }

            if (_stats != null)
            {
                _stats.RecalculateStats();
            }

            if (HasRoomShieldMantle && _health != null)
            {
                _health.SetMantleShield(true);
            }
        }
    }
}
