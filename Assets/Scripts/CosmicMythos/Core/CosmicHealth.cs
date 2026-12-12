using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace CosmicMythos
{
    /// <summary>
    /// Shared 2D health component for Players, Enemies, and Bosses.
    /// Supports Isaac-style invulnerability frames and SpriteRenderer damage flashes.
    /// </summary>
    public class CosmicHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        public float maxHealth = 100f;
        public float currentHealth;
        public bool isPlayer = false;

        [Header("Soul Fire (Isaac-Style Soul Hearts)")]
        public float maxSoulFire = 100f;
        public float startingSoulFire = 0f;
        public float soulFire = 0f;

        [Header("Void Ash (Isaac-Style Black Hearts)")]
        public float maxVoidAsh = 100f;
        public float voidAsh = 0f;
        public float voidAshShatterDamage = 42f;
        public float voidAshShatterRadius = 14f;

        [Header("Invulnerability (I-Frames & Room Shield)")]
        public float invulnerabilityDuration = 0.75f;
        public bool isInvulnerable = false;
        public bool mantleShieldActive = false;

        [Header("2D Visual Feedback")]
        public SpriteRenderer targetSpriteRenderer;
        public Color damageFlashColor = Color.white;
        public float flashDuration = 0.1f;

        [Header("Events")]
        public UnityEvent<float, float> onHealthChanged;
        public UnityEvent<float, float> onSoulFireChanged;
        public UnityEvent onDeath;

        private Color _originalColor = Color.white;
        private float _iFrameTimer;
        private float _temporaryInvulnTimer;
        private bool _isDead;
        private Coroutine _flashCoroutine;

        public bool IsDead => _isDead;

        private void Awake()
        {
            currentHealth = maxHealth;
            soulFire = Mathf.Clamp(startingSoulFire, 0f, maxSoulFire);

            if (targetSpriteRenderer == null)
            {
                targetSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            if (targetSpriteRenderer != null)
            {
                _originalColor = targetSpriteRenderer.color;
            }
        }

        private void Start()
        {
            onHealthChanged?.Invoke(currentHealth, maxHealth);
            onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
        }

        private void Update()
        {
            if (_iFrameTimer > 0f)
            {
                _iFrameTimer -= Time.deltaTime;
            }

            if (_temporaryInvulnTimer > 0f)
            {
                _temporaryInvulnTimer -= Time.deltaTime;
            }

            isInvulnerable = _iFrameTimer > 0f || _temporaryInvulnTimer > 0f;

            if (isPlayer && targetSpriteRenderer != null && _flashCoroutine == null)
            {
                Color c = targetSpriteRenderer.color;
                c.a = isInvulnerable ? (Mathf.Sin(Time.time * 36f) > 0f ? 0.35f : 0.95f) : 1f;
                targetSpriteRenderer.color = c;
            }
        }

        /// <summary>
        /// Grants temporary invulnerability (e.g., from dash agility or active relics).
        /// </summary>
        public void GrantTemporaryInvulnerability(float duration)
        {
            if (duration > _temporaryInvulnTimer)
            {
                _temporaryInvulnTimer = duration;
                isInvulnerable = true;
            }
        }

        /// <summary>
        /// Applies damage. Soul Fire absorbs damage before base health unless bypassSoulFire is true.
        /// Set ignoreIFrames = true for environmental hazards or Prayer Altar sacrifices.
        /// </summary>
        public void TakeDamage(float amount, bool ignoreIFrames = false, bool bypassSoulFire = false)
        {
            if (_isDead || amount <= 0f) return;
            if (isInvulnerable && !ignoreIFrames) return;

            if (isPlayer && mantleShieldActive && !ignoreIFrames)
            {
                mantleShieldActive = false;
                GrantTemporaryInvulnerability(0.85f);
                onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
                CosmicAudioManager.Instance?.PlaySoulFire();
                CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.75f, 0.96f, 1f), 14, 5.2f, 0.35f, 0.3f);
                return;
            }

            float remainingDamage = amount;
            if (!bypassSoulFire && voidAsh > 0f)
            {
                float prevVoidAsh = voidAsh;
                float absorbedVoid = Mathf.Min(voidAsh, remainingDamage);
                voidAsh -= absorbedVoid;
                remainingDamage -= absorbedVoid;
                onSoulFireChanged?.Invoke(soulFire, maxSoulFire);

                int prevBlocks = Mathf.CeilToInt(prevVoidAsh / 25f);
                int newBlocks = Mathf.CeilToInt(voidAsh / 25f);
                if (newBlocks < prevBlocks)
                {
                    TriggerVoidAshNova();
                }
            }

            if (!bypassSoulFire && soulFire > 0f)
            {
                float absorbed = Mathf.Min(soulFire, remainingDamage);
                soulFire -= absorbed;
                remainingDamage -= absorbed;
                onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
            }

            if (remainingDamage > 0f)
            {
                currentHealth = Mathf.Clamp(currentHealth - remainingDamage, 0f, maxHealth);
                onHealthChanged?.Invoke(currentHealth, maxHealth);
                if (isPlayer && currentHealth > 0f && TryGetComponent(out SiblingInventory inv))
                {
                    inv.TryTriggerScapular(currentHealth);
                }
            }

            if (DamageNumberSpawner.Instance != null)
            {
                DamageNumberSpawner.Instance.SpawnDamage(transform.position, amount, isPlayer);
            }

            if (CosmicCamera2D.Instance != null)
            {
                CosmicCamera2D.Instance.Shake(isPlayer ? 0.25f : 0.08f, isPlayer ? 0.16f : 0.08f);
            }

            CosmicAudioManager.Instance?.PlayHit();

            if (targetSpriteRenderer != null && gameObject.activeInHierarchy)
            {
                if (_flashCoroutine != null) StopCoroutine(_flashCoroutine);
                _flashCoroutine = StartCoroutine(DamageFlashRoutine());
            }

            if (isPlayer && !ignoreIFrames && invulnerabilityDuration > 0f)
            {
                _iFrameTimer = invulnerabilityDuration;
                isInvulnerable = true;
            }

            if (currentHealth <= 0f)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            if (_isDead || amount <= 0f) return;

            currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
            onHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void SetBaseTint(Color tint)
        {
            _originalColor = tint;
            if (targetSpriteRenderer != null)
            {
                targetSpriteRenderer.color = tint;
            }
        }

        /// <summary>
        /// Grants Soul Fire (shielding health absorbed before base health). Returns true if any was added.
        /// </summary>
        public bool AddSoulFire(float amount)
        {
            if (_isDead || amount <= 0f || soulFire >= maxSoulFire) return false;

            soulFire = Mathf.Clamp(soulFire + amount, 0f, maxSoulFire);
            onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
            return true;
        }

        public bool AddVoidAsh(float amount)
        {
            if (_isDead || amount <= 0f || voidAsh >= maxVoidAsh) return false;

            voidAsh = Mathf.Clamp(voidAsh + amount, 0f, maxVoidAsh);
            onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
            return true;
        }

        private void TriggerVoidAshNova()
        {
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.45f, 0.14f, 0.72f), 22, 7.5f, 0.42f, 0.34f);
            CosmicCamera2D.Instance?.Shake(0.32f, 0.22f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, voidAshShatterRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth enemyHealth) && !enemyHealth.isPlayer)
                {
                    enemyHealth.TakeDamage(voidAshShatterDamage);
                }
            }

            if (isPlayer)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner("VOID ASH SHATTERED!", "A necrotic nova blasts across the void!");
            }
        }

        public void IncreaseMaxSoulFire(float bonus, bool fillBonusAmount = false)
        {
            maxSoulFire = Mathf.Max(0f, maxSoulFire + bonus);
            if (fillBonusAmount && bonus > 0f)
            {
                soulFire = Mathf.Clamp(soulFire + bonus, 0f, maxSoulFire);
            }
            onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
        }

        public void IncreaseMaxHealth(float bonus, bool healBonusAmount = true)
        {
            maxHealth = Mathf.Max(1f, maxHealth + bonus);
            if (healBonusAmount) currentHealth = Mathf.Min(maxHealth, currentHealth + bonus);
            onHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void SetMantleShield(bool active)
        {
            if (mantleShieldActive == active) return;
            mantleShieldActive = active;
            onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
        }

        public void ResetHealthForNewRun()
        {
            _isDead = false;
            _iFrameTimer = 0f;
            _temporaryInvulnTimer = 0f;
            isInvulnerable = false;
            mantleShieldActive = false;
            currentHealth = maxHealth;
            soulFire = Mathf.Clamp(startingSoulFire, 0f, maxSoulFire);
            voidAsh = 0f;
            if (targetSpriteRenderer != null) targetSpriteRenderer.color = _originalColor;
            onHealthChanged?.Invoke(currentHealth, maxHealth);
            onSoulFireChanged?.Invoke(soulFire, maxSoulFire);
        }

        private IEnumerator DamageFlashRoutine()
        {
            targetSpriteRenderer.color = damageFlashColor;
            yield return new WaitForSeconds(flashDuration);
            targetSpriteRenderer.color = _originalColor;
            _flashCoroutine = null;
        }

        private void Die()
        {
            if (_isDead) return;

            if (isPlayer && TryGetComponent(out SiblingInventory inv) && inv.TryConsumeExtraLife())
            {
                currentHealth = Mathf.Max(25f, maxHealth * 0.5f);
                AddSoulFire(15f);
                GrantTemporaryInvulnerability(2.5f);
                onHealthChanged?.Invoke(currentHealth, maxHealth);
                CosmicAudioManager.Instance?.PlaySoulFire();
                CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.85f, 0.35f), 20, 6f, 0.45f, 0.32f);
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Nine Cuts Revival!",
                    $"Extra Life consumed ({inv.ExtraLivesRemaining} left)!"
                );
                return;
            }

            _isDead = true;
            onDeath?.Invoke();

            if (!isPlayer)
            {
                CosmicAudioManager.Instance?.PlayEnemyDeath();
                CosmicVFXSpawner.Instance?.SpawnEnemyDeathBurst(transform.position);
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
