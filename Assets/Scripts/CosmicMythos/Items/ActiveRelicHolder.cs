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
        private Rigidbody2D _rb;

        public bool IsReady => equippedActiveRelic != null && currentCharge >= equippedActiveRelic.maxChargeRequirement;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _stats = GetComponent<SiblingStats>();
            _controller = GetComponent<SiblingController2D>();
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (equippedActiveRelic == null || Time.timeScale <= 0f) return;

            if (equippedActiveRelic.chargeMode == ActiveChargeMode.SecondsCooldown
                && currentCharge < equippedActiveRelic.maxChargeRequirement)
            {
                currentCharge = Mathf.Min(equippedActiveRelic.maxChargeRequirement, currentCharge + Time.deltaTime);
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
                currentCharge = Mathf.Min(equippedActiveRelic.maxChargeRequirement, currentCharge + 1f);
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
            currentCharge = 0f;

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
                    break;

                case ActiveRelicEffect.VoidBlink:
                    PerformVoidBlink2D(aimDir, relic.effectRadius, scaledDamage);
                    break;

                case ActiveRelicEffect.ShatterVolley:
                    DamageAllEnemiesInRadius2D(transform.position, relic.effectRadius, scaledDamage * 0.8f);
                    break;
            }
        }

        private void FirePillarBeam2D(Vector2 direction, float damage, float length)
        {
            Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, 1.1f, dir, length);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D col = hits[i].collider;
                if (col != null && col.CompareTag("Enemy") && col.TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                }
            }
        }

        private void DamageAllEnemiesInRadius2D(Vector2 center, float radius, float damage)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].CompareTag("Enemy") && hits[i].TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                }
            }
        }

        private void PerformVoidBlink2D(Vector2 direction, float distance, float arrivalDamage)
        {
            Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            Vector2 targetPos = (Vector2)transform.position + dir * distance;

            if (_rb != null) _rb.position = targetPos;
            else transform.position = targetPos;

            if (_health != null) _health.GrantTemporaryInvulnerability(0.4f);
            DamageAllEnemiesInRadius2D(targetPos, 4f, arrivalDamage);
        }
    }
}
