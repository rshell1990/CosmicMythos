using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 1-Slot Active Relic holder on the Player Sibling. Triggered with R.
    /// </summary>
    public class ActiveRelicHolder : MonoBehaviour
    {
        [Header("1-Slot Active Relic")]
        public ActiveRelicData equippedActiveRelic;
        public KeyCode activateKey = KeyCode.R;
        public float currentCharge = 0f;

        private CosmicHealth _health;
        private SiblingStats _stats;
        private SiblingController2D _controller;
        private SiblingInventory _inventory;
        private Rigidbody2D _rb;
        private Coroutine _aegisCoroutine;

        public float EffectiveMaxCharge => equippedActiveRelic != null
            ? equippedActiveRelic.maxChargeRequirement * (_inventory != null && _inventory.HasDoubleActiveCharge ? 2f : 1f)
            : 0f;

        public bool IsReady => equippedActiveRelic != null && currentCharge >= equippedActiveRelic.maxChargeRequirement;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _stats = GetComponent<SiblingStats>();
            _controller = GetComponent<SiblingController2D>();
            _inventory = GetComponent<SiblingInventory>();
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (equippedActiveRelic == null || Time.timeScale <= 0f) return;

            float maxCap = EffectiveMaxCharge;
            if (equippedActiveRelic.chargeMode == ActiveChargeMode.SecondsCooldown
                && currentCharge < maxCap)
            {
                currentCharge = Mathf.Min(maxCap, currentCharge + Time.deltaTime);
            }

            if (Input.GetKeyDown(activateKey) && IsReady)
            {
                TriggerActiveRelic();
            }
        }

        public void OnRoomCleared()
        {
            if (equippedActiveRelic != null && equippedActiveRelic.chargeMode == ActiveChargeMode.RoomClears)
            {
                currentCharge = Mathf.Min(EffectiveMaxCharge, currentCharge + 1f);
            }
        }

        public void EquipActiveRelic(ActiveRelicData newRelic, Vector3 swapDropPosition)
        {
            if (newRelic == null) return;

            if (equippedActiveRelic != null && equippedActiveRelic.worldPickupPrefab != null)
            {
                GameObject dropped = Instantiate(equippedActiveRelic.worldPickupPrefab, swapDropPosition, Quaternion.identity);
                if (dropped.TryGetComponent(out ActiveRelicWorldPickup2D worldItem))
                {
                    worldItem.relicData = equippedActiveRelic;
                    worldItem.savedCharge = currentCharge;
                    worldItem.StartCooldown(1.25f);
                }
            }

            equippedActiveRelic = newRelic;
            currentCharge = newRelic.maxChargeRequirement;

            CosmicModalUIController.Instance?.ShowPickupBanner(newRelic.relicName, newRelic.description);
        }

        private void TriggerActiveRelic()
        {
            ActiveRelicData relic = equippedActiveRelic;
            if (relic.effectType == ActiveRelicEffect.SoulConverter && (_health == null || _health.soulFire < 25f))
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("Soul Converter", "Requires at least 25 Soul Fire to convert!");
                return;
            }

            currentCharge = Mathf.Max(0f, currentCharge - relic.maxChargeRequirement);

            Vector2 aimDir = _controller != null ? _controller.AimDirection : Vector2.right;
            if (relic.effectVFXPrefab != null)
            {
                float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
                Instantiate(relic.effectVFXPrefab, transform.position, Quaternion.Euler(0f, 0f, angle));
            }

            float powerBonus = _stats != null ? _stats.Power * 1.5f : 0f;
            float scaledDamage = relic.effectPower + powerBonus;

            switch (relic.effectType)
            {
                case ActiveRelicEffect.The5thPillarBeam:
                    FirePillarBeam2D(aimDir, scaledDamage, Mathf.Max(10f, relic.effectRadius * 2f));
                    break;

                case ActiveRelicEffect.SymphonyOfDestruction:
                    DamageAllEnemiesInRadius2D(transform.position, relic.effectRadius * 2f, scaledDamage);
                    break;

                case ActiveRelicEffect.MothersEmbraceHeal:
                    if (_health != null)
                    {
                        _health.Heal(relic.effectPower);
                        _health.GrantTemporaryInvulnerability(2.0f);
                    }
                    CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 1f, 0.72f), 14, 4.5f, 0.4f, 0.3f);
                    CosmicAudioManager.Instance?.PlaySoulFire();
                    break;

                case ActiveRelicEffect.VoidBlink:
                    PerformVoidBlink2D(aimDir, relic.effectRadius, scaledDamage);
                    break;

                case ActiveRelicEffect.ShatterVolley:
                    DamageAllEnemiesInRadius2D(transform.position, relic.effectRadius, scaledDamage * 0.8f);
                    CosmicVFXSpawner.Instance?.SpawnExplosionBurst(transform.position);
                    CosmicAudioManager.Instance?.PlayExplosion();
                    CosmicCamera2D.Instance?.Shake(0.28f, 0.2f);
                    break;

                case ActiveRelicEffect.EternalDiceReroll:
                    RerollNearbyPedestals2D();
                    break;

                case ActiveRelicEffect.SwarmConjure:
                    ConjureWispSwarm2D(relic);
                    break;

                case ActiveRelicEffect.VoidGrimoire:
                    DamageAllEnemiesInRadius2D(transform.position, Mathf.Max(14f, relic.effectRadius * 2f), scaledDamage * 1.4f);
                    CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 0.16f, 0.85f), 26, 8f, 0.45f, 0.35f);
                    break;

                case ActiveRelicEffect.SoulConverter:
                    if (_health != null && _health.soulFire >= 25f)
                    {
                        _health.TakeDamage(25f, ignoreIFrames: true, bypassSoulFire: false);
                        _health.IncreaseMaxHealth(15f, healBonusAmount: true);
                        CosmicAudioManager.Instance?.PlaySoulFire();
                        CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.42f, 0.55f), 16, 5f, 0.38f, 0.28f);
                        CosmicModalUIController.Instance?.ShowPickupBanner("Soul Converter", "25 Soul Fire transmuted into +15 Max Life!");
                    }
                    break;

                case ActiveRelicEffect.CosmicD20PickupReroll:
                    RerollNearbyLoosePickups2D(relic);
                    break;

                case ActiveRelicEffect.AstralAegisShield:
                    ActivateAstralAegis2D(relic.effectRadius > 0.5f ? relic.effectRadius : 5.5f, scaledDamage * 0.45f);
                    break;
            }
        }

        private void FirePillarBeam2D(Vector2 direction, float damage, float length)
        {
            Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            Vector3 start = transform.position + (Vector3)(dir * 0.45f);
            Vector3 end = start + (Vector3)(dir * length);

            CosmicBeamEffect2D.SpawnBeam(
                start,
                end,
                new Color(1f, 0.82f, 0.25f, 0.92f),
                new Color(1f, 0.98f, 0.88f, 1f),
                0.95f,
                0.38f
            );
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicCamera2D.Instance?.Shake(0.32f, 0.22f);

            RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, 1.1f, dir, length);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D col = hits[i].collider;
                if (col != null && col.CompareTag("Enemy") && col.TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(col.transform.position, new Color(1f, 0.9f, 0.35f));
                }
            }
        }

        private void DamageAllEnemiesInRadius2D(Vector2 center, float radius, float damage)
        {
            CosmicVFXSpawner.Instance?.SpawnBurst(center, new Color(0.55f, 0.92f, 1f), 22, 7.5f, 0.45f, 0.36f);
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicCamera2D.Instance?.Shake(0.34f, 0.24f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].CompareTag("Enemy") && hits[i].TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(hits[i].transform.position, Color.cyan);
                }
            }
        }

        private void PerformVoidBlink2D(Vector2 direction, float distance, float arrivalDamage)
        {
            Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            Vector2 startPos = transform.position;
            CosmicVFXSpawner.Instance?.SpawnBurst(startPos, new Color(0.75f, 0.45f, 1f), 12, 4.5f, 0.3f, 0.25f);

            Vector2 targetPos = startPos + dir * distance;

            if (_rb != null) _rb.position = targetPos;
            else transform.position = targetPos;

            CosmicAudioManager.Instance?.PlayDash();
            if (_health != null) _health.GrantTemporaryInvulnerability(0.4f);
            DamageAllEnemiesInRadius2D(targetPos, 4f, arrivalDamage);
        }

        private void RerollNearbyPedestals2D()
        {
            const float radius = 16f;
            int rerolled = 0;

            RelicWorldPickup2D[] relics = FindObjectsByType<RelicWorldPickup2D>(FindObjectsSortMode.None);
            for (int i = 0; i < relics.Length; i++)
            {
                if (Vector2.Distance(transform.position, relics[i].transform.position) <= radius)
                {
                    relics[i].RerollRelic();
                    rerolled++;
                }
            }

            ShopPedestalVending2D[] shopStalls = FindObjectsByType<ShopPedestalVending2D>(FindObjectsSortMode.None);
            for (int i = 0; i < shopStalls.Length; i++)
            {
                if (Vector2.Distance(transform.position, shopStalls[i].transform.position) <= radius)
                {
                    shopStalls[i].StockPedestal();
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(shopStalls[i].transform.position, Color.cyan);
                    rerolled++;
                }
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicModalUIController.Instance?.ShowPickupBanner(
                "Die of the Mother",
                rerolled > 0 ? $"Rerolled {rerolled} pedestal(s) in the chamber!" : "No pedestals nearby to reroll."
            );
        }

        private void ConjureWispSwarm2D(ActiveRelicData relic)
        {
            GameObject wispPrefab = relic.summonPrefab;
            if (wispPrefab == null && TryGetComponent(out DevotionThresholdManager devMgr))
            {
                wispPrefab = devMgr.wispMinionPrefab;
            }
            if (wispPrefab == null) return;

            int baseCount = Mathf.Max(2, Mathf.RoundToInt(relic.effectPower));
            if (SiblingInventory.IsFamiliarEmpowered(transform))
            {
                baseCount += 2;
            }

            CosmicWispMinion2D.SpawnSwarm(wispPrefab, transform, transform.position, baseCount);
            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 0.95f, 1f), 12, 4.5f, 0.35f, 0.28f);
        }

        private void ActivateAstralAegis2D(float duration, float tickDamage)
        {
            if (_health != null)
            {
                _health.GrantTemporaryInvulnerability(duration);
            }
            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.9f, 0.45f), 18, 5.5f, 0.4f, 0.3f);
            CosmicModalUIController.Instance?.ShowPickupBanner("VEIL OF THE FIRST NIGHT", $"Invulnerable for {duration:F1}s!");

            if (_aegisCoroutine != null) StopCoroutine(_aegisCoroutine);
            _aegisCoroutine = StartCoroutine(AegisAuraRoutine(duration, tickDamage));
        }

        private IEnumerator AegisAuraRoutine(float duration, float contactDamage)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.9f);
                for (int i = 0; i < hits.Length; i++)
                {
                    if (hits[i].CompareTag("Enemy") && hits[i].TryGetComponent(out CosmicHealth enemyHp) && !enemyHp.isPlayer)
                    {
                        enemyHp.TakeDamage(contactDamage);
                        CosmicVFXSpawner.Instance?.SpawnHitSparks(hits[i].transform.position, new Color(1f, 0.9f, 0.45f));
                    }
                }
                elapsed += 0.25f;
                yield return new WaitForSeconds(0.25f);
            }
            _aegisCoroutine = null;
        }

        private void RerollNearbyLoosePickups2D(ActiveRelicData relic)
        {
            if (relic == null || relic.d20PickupPool == null || relic.d20PickupPool.Count == 0)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("The D20 Shard", "No pickup pool configured.");
                return;
            }

            const float radius = 16f;
            List<GameObject> toReplace = new List<GameObject>();
            CollectPickupsInRange<CurrencyWorldPickup2D>(radius, toReplace);
            CollectPickupsInRange<HealthPickup2D>(radius, toReplace);
            CollectPickupsInRange<SoulFirePickup2D>(radius, toReplace);
            CollectPickupsInRange<VoidAshPickup2D>(radius, toReplace);
            CollectPickupsInRange<EchoWorldPickup2D>(radius, toReplace);
            CollectPickupsInRange<CapsuleWorldPickup2D>(radius, toReplace);

            for (int i = 0; i < toReplace.Count; i++)
            {
                GameObject oldObj = toReplace[i];
                if (oldObj == null) continue;
                Vector3 pos = oldObj.transform.position;
                Transform parent = oldObj.transform.parent;
                Destroy(oldObj);

                GameObject nextPrefab = relic.d20PickupPool[Random.Range(0, relic.d20PickupPool.Count)];
                if (nextPrefab != null)
                {
                    Instantiate(nextPrefab, pos, Quaternion.identity, parent);
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(pos, new Color(0.55f, 0.95f, 1f));
                }
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicModalUIController.Instance?.ShowPickupBanner(
                "The D20 Shard",
                toReplace.Count > 0 ? $"Transmuted {toReplace.Count} drop(s) in the chamber!" : "No loose drops nearby to reroll."
            );
        }

        private void CollectPickupsInRange<T>(float radius, List<GameObject> results) where T : Component
        {
            T[] found = FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && Vector2.Distance(transform.position, found[i].transform.position) <= radius)
                {
                    results.Add(found[i].gameObject);
                }
            }
        }
    }
}
