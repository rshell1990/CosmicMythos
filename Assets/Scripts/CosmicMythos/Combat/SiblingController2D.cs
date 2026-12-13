using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 2D top-down Sibling controller supporting WASD/Stick movement, Agility-scaled Dash with i-frames,
    /// Mouse/Gamepad twin-stick aiming on the XY plane, and Hymn Deck casting.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SiblingStats), typeof(HymnDeckController))]
    public class SiblingController2D : MonoBehaviour
    {
        [Header("Combat & Firing")]
        public Transform firePoint;
        public Transform aimPivot;
        public GameObject fallbackProjectilePrefab;
        public float dashCooldown = 0.9f;
        [Tooltip("Fraction of player movement velocity inherited by fired tears (Isaac momentum)")]
        [Range(0f, 1f)] public float tearMomentumFactor = 0.35f;
        public bool allowArrowKeyShooting = true;

        [Header("Optional Gamepad Aim Axes (Leave blank if not in InputManager)")]
        public string rightStickXAxis = "";
        public string rightStickYAxis = "";
        public float stickDeadzone = 0.25f;

        private Rigidbody2D _rb;
        private SiblingStats _stats;
        private SiblingInventory _inventory;
        private HymnDeckController _deck;
        private CosmicHealth _health;
        private SiblingSignaturePassive _signature;
        private SpriteRenderer _spriteRenderer;
        private Camera _mainCam;

        private Vector2 _moveInput;
        private Vector2 _aimDirection = Vector2.right;
        private Vector2 _dashDirection;
        private Vector2 _knockbackVelocity;
        private Vector3 _baseScale = Vector3.one;
        private float _fireCooldownTimer;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private float _dashGhostTimer;
        private float _walkBobPhase;
        private bool _isDashing;
        private bool _arrowFireHeld;
        private readonly HashSet<int> _dashHitIds = new HashSet<int>();

        public Vector2 AimDirection => _aimDirection;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;

            _stats = GetComponent<SiblingStats>();
            _inventory = GetComponent<SiblingInventory>();
            _deck = GetComponent<HymnDeckController>();
            _health = GetComponent<CosmicHealth>();
            _signature = GetComponent<SiblingSignaturePassive>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _baseScale = transform.localScale;
            _mainCam = Camera.main;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            ReadMovementAndDashInput();
            UpdateAimDirection();
            UpdateMovementVisuals();
            HandleFiring();
        }

        private void FixedUpdate()
        {
            if (Time.timeScale <= 0f) return;

            if (_isDashing)
            {
                _rb.linearVelocity = _dashDirection * _stats.DashSpeed;
                ApplyDashRammingImpact();
                _dashTimer -= Time.fixedDeltaTime;
                if (_dashTimer <= 0f)
                {
                    _isDashing = false;
                }
            }
            else
            {
                _rb.linearVelocity = (_moveInput * _stats.MoveSpeed) + _knockbackVelocity;
            }

            _knockbackVelocity = Vector2.Lerp(_knockbackVelocity, Vector2.zero, Time.fixedDeltaTime * 14f);
        }

        public void ApplyKnockback(Vector2 impulse)
        {
            _knockbackVelocity += impulse;
        }

        private void ReadMovementAndDashInput()
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");
            _moveInput = new Vector2(moveX, moveY);
            if (_moveInput.sqrMagnitude > 1f) _moveInput.Normalize();

            if (_dashCooldownTimer > 0f) _dashCooldownTimer -= Time.deltaTime;

            bool dashPressed = Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.LeftShift)
                || Input.GetKeyDown(KeyCode.JoystickButton0);

            if (dashPressed && _dashCooldownTimer <= 0f && !_isDashing)
            {
                _isDashing = true;
                _dashHitIds.Clear();
                _dashTimer = _stats.DashDuration;
                _dashCooldownTimer = dashCooldown;
                _dashDirection = _moveInput.sqrMagnitude > 0.01f ? _moveInput.normalized : _aimDirection;

                if (_health != null)
                {
                    _health.GrantTemporaryInvulnerability(_stats.DashIFrames);
                }

                _signature?.OnSiblingDash(transform.position);
                CosmicAudioManager.Instance?.PlayDash();
            }
        }

        private void ApplyDashRammingImpact()
        {
            if (_inventory == null || !_inventory.HasDashRamming || _stats == null) return;

            float ramDmg = Mathf.Max(8f, _stats.Power * 2.2f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.9f);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D col = hits[i];
                if (col == null || !col.CompareTag("Enemy")) continue;
                int id = col.gameObject.GetInstanceID();
                if (!_dashHitIds.Add(id)) continue;

                if (col.TryGetComponent(out CosmicHealth enemyHp) && !enemyHp.IsDead)
                {
                    enemyHp.TakeDamage(ramDmg);
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(col.transform.position, new Color(1f, 0.72f, 0.25f));
                }
                if (col.TryGetComponent(out CosmicEnemyAI2D ai))
                {
                    ai.ApplyKnockback(_dashDirection * 8.5f);
                }
            }
        }

        private void UpdateAimDirection()
        {
            _arrowFireHeld = false;
            bool usedDiscreteOrStick = false;

            // 1. Isaac-style 4-Way Cardinal Arrow Key Shooting
            if (allowArrowKeyShooting)
            {
                Vector2 arrowDir = Vector2.zero;
                if (Input.GetKey(KeyCode.UpArrow)) arrowDir += Vector2.up;
                if (Input.GetKey(KeyCode.DownArrow)) arrowDir += Vector2.down;
                if (Input.GetKey(KeyCode.LeftArrow)) arrowDir += Vector2.left;
                if (Input.GetKey(KeyCode.RightArrow)) arrowDir += Vector2.right;

                if (arrowDir.sqrMagnitude > 0.01f)
                {
                    _aimDirection = arrowDir.normalized;
                    _arrowFireHeld = true;
                    usedDiscreteOrStick = true;
                }
            }

            // 2. Gamepad Right Stick
            if (!usedDiscreteOrStick && !string.IsNullOrEmpty(rightStickXAxis) && !string.IsNullOrEmpty(rightStickYAxis))
            {
                float sx = Input.GetAxisRaw(rightStickXAxis);
                float sy = Input.GetAxisRaw(rightStickYAxis);
                Vector2 stickDir = new Vector2(sx, sy);
                if (stickDir.magnitude >= stickDeadzone)
                {
                    _aimDirection = stickDir.normalized;
                    usedDiscreteOrStick = true;
                }
            }

            // 3. Mouse Twin-Stick Aim
            if (!usedDiscreteOrStick)
            {
                if (_mainCam == null) _mainCam = Camera.main;
                if (_mainCam != null)
                {
                    Vector3 mouseScreen = Input.mousePosition;
                    mouseScreen.z = Mathf.Abs(_mainCam.transform.position.z - transform.position.z);
                    Vector3 mouseWorld = _mainCam.ScreenToWorldPoint(mouseScreen);
                    Vector2 dir = (Vector2)mouseWorld - (Vector2)transform.position;
                    if (dir.sqrMagnitude > 0.001f)
                    {
                        _aimDirection = dir.normalized;
                    }
                }
            }

            if (aimPivot != null && _aimDirection.sqrMagnitude > 0.001f)
            {
                float angleDeg = Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg;
                aimPivot.rotation = Quaternion.Euler(0f, 0f, angleDeg);
            }
        }

        private void HandleFiring()
        {
            if (_fireCooldownTimer > 0f)
            {
                _fireCooldownTimer -= Time.deltaTime;
            }

            bool fireHeld = _arrowFireHeld || Input.GetMouseButton(0) || Input.GetKey(KeyCode.JoystickButton2);
            if (fireHeld && _fireCooldownTimer <= 0f)
            {
                if (_deck.TryConsumeCast(out HymnAttackData castHymn, out float recastDelay, out bool wasCharged))
                {
                    float recastMult = FireHymnVolley(castHymn, wasCharged);
                    CosmicAudioManager.Instance?.PlayTear();
                    _fireCooldownTimer = recastDelay * recastMult;
                }
            }
        }

        private float FireHymnVolley(HymnAttackData hymn, bool wasCharged)
        {
            float sigDamageMult = 1f;
            float sigSpeedMult = 1f;
            float sigRecastMult = 1f;
            int sigBounce = 0;
            bool isGoldenCrit = false;

            if (_signature != null)
            {
                _signature.OnBeforeFireVolley(out sigDamageMult, out sigSpeedMult, out sigRecastMult, out sigBounce, out isGoldenCrit);
            }

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            int totalShots = Mathf.Max(1, hymn.baseProjectilesPerCast) + _stats.ExtraProjectiles;
            if (wasCharged)
            {
                totalShots += _stats.ChargedMultishot;
            }

            float spread = hymn.spreadAngle;
            float startAngle = -spread * (totalShots - 1) * 0.5f;

            float shotDamage = _stats.Power * hymn.powerMultiplier * sigDamageMult;
            float shotSpeed = _stats.Velocity * hymn.velocityMultiplier * sigSpeedMult;
            float shotLifetime = _stats.CalculateProjectileLifetime(hymn) / Mathf.Max(0.25f, sigSpeedMult);

            var activeModules = _inventory != null ? _inventory.ActiveModules : null;
            bool spawnStars = false;
            bool spectralPierceEnv = false;
            bool crossTriggered = false;
            float directCritMult = 1f;
            StarTearModule starModule = null;
            CosmicWispSwarmModule wispModule = null;
            if (activeModules != null)
            {
                for (int m = 0; m < activeModules.Count; m++)
                {
                    if (activeModules[m] == null) continue;
                    if (activeModules[m] is StarTearModule stm)
                    {
                        spawnStars = true;
                        starModule = stm;
                    }
                    else if (activeModules[m] is CosmicWispSwarmModule wsm)
                    {
                        wispModule = wsm;
                    }
                    else if (activeModules[m] is SpectralTearModule)
                    {
                        spectralPierceEnv = true;
                    }
                    if (activeModules[m].ShouldFireCardinalCross(transform))
                    {
                        crossTriggered = true;
                    }
                    directCritMult *= activeModules[m].RollDirectDamageMultiplier(transform);
                }
            }

            if (hymn.castStyle == HymnCastStyle.PillarBeam)
            {
                FirePillarBeamVolley(hymn, spawnPos, totalShots, startAngle, spread, shotDamage * directCritMult, isGoldenCrit || directCritMult > 1.05f, spectralPierceEnv, crossTriggered, starModule, activeModules);
                return sigRecastMult;
            }

            if (hymn.castStyle == HymnCastStyle.RadialNova)
            {
                FireRadialNovaAttack(hymn, spawnPos, totalShots, shotDamage * directCritMult, isGoldenCrit || directCritMult > 1.05f, activeModules);
                return sigRecastMult;
            }

            if (hymn.castStyle == HymnCastStyle.ExplosiveOrb)
            {
                FireExplosiveOrbVolley(hymn, spawnPos, totalShots, startAngle, spread, shotDamage * directCritMult, shotSpeed, shotLifetime, starModule, wispModule, activeModules);
                return sigRecastMult;
            }

            GameObject prefab = hymn.projectilePrefab != null ? hymn.projectilePrefab : fallbackProjectilePrefab;
            if (prefab == null) return 1f;

            Vector2 inheritedVel = (_rb != null ? _rb.linearVelocity : _moveInput * _stats.MoveSpeed) * tearMomentumFactor;

            for (int i = 0; i < totalShots; i++)
            {
                float angle = startAngle + (spread * i);
                Vector2 shotDir = RotateVector2(_aimDirection, angle);
                SpawnProjectileShot(prefab, spawnPos, shotDir, shotDamage, shotSpeed, shotLifetime, sigBounce, spawnStars, isGoldenCrit, activeModules, inheritedVel);
            }

            if (crossTriggered)
            {
                float[] cardinalAngles = { 90f, 180f, 270f };
                for (int c = 0; c < cardinalAngles.Length; c++)
                {
                    Vector2 sideDir = RotateVector2(_aimDirection, cardinalAngles[c]);
                    SpawnProjectileShot(prefab, spawnPos, sideDir, shotDamage, shotSpeed, shotLifetime, sigBounce, spawnStars, isGoldenCrit, activeModules, inheritedVel);
                }
            }

            return sigRecastMult;
        }

        private void SpawnProjectileShot(
            GameObject prefab,
            Vector3 spawnPos,
            Vector2 shotDir,
            float shotDamage,
            float shotSpeed,
            float shotLifetime,
            int sigBounce,
            bool spawnStars,
            bool isGoldenCrit,
            IReadOnlyList<ProjectileBehaviorModule> activeModules,
            Vector2 inheritedVel)
        {
            GameObject projObj = Instantiate(prefab, spawnPos, Quaternion.identity);

            if (isGoldenCrit && projObj.TryGetComponent(out SpriteRenderer psr))
            {
                psr.color = new Color(1f, 0.85f, 0.25f, 1f);
            }

            if (projObj.TryGetComponent(out CosmicProjectile2D proj))
            {
                proj.damage = shotDamage;
                proj.speed = shotSpeed;
                proj.lifetime = shotLifetime;
                proj.wallBouncesRemaining += sigBounce;
                proj.projectilePrefab = prefab;
                proj.ownerTransform = transform;
                proj.Initialize(shotDir, _stats.SplitGenerations, spawnStars, activeModules, inheritedVel);
            }
        }

        private void FirePillarBeamVolley(
            HymnAttackData hymn,
            Vector3 spawnPos,
            int totalShots,
            float startAngle,
            float spread,
            float damage,
            bool isGoldenCrit,
            bool spectralPierceEnv,
            bool crossTriggered,
            StarTearModule starModule,
            IReadOnlyList<ProjectileBehaviorModule> activeModules)
        {
            float maxBeamRange = Mathf.Max(6f, _stats.Reach * hymn.reachMultiplier * 0.88f);
            Color beamOuter = isGoldenCrit ? new Color(1f, 0.88f, 0.25f, 0.95f) : hymn.beamTint;
            Color beamInner = new Color(1f, 0.98f, 0.92f, 1f);
            float beamWidth = Mathf.Clamp(0.45f + (totalShots - 1) * 0.04f, 0.45f, 0.85f);

            List<float> beamAngles = new List<float>();
            for (int i = 0; i < totalShots; i++)
            {
                beamAngles.Add(startAngle + (spread * i));
            }
            if (crossTriggered)
            {
                beamAngles.Add(90f);
                beamAngles.Add(180f);
                beamAngles.Add(270f);
            }

            for (int i = 0; i < beamAngles.Count; i++)
            {
                Vector2 shotDir = RotateVector2(_aimDirection, beamAngles[i]).normalized;

                float beamLen = maxBeamRange;
                RaycastHit2D[] envHits = Physics2D.RaycastAll(spawnPos, shotDir, maxBeamRange);
                for (int e = 0; e < envHits.Length; e++)
                {
                    Collider2D envCol = envHits[e].collider;
                    if (envCol == null || !envCol.CompareTag("Environment")) continue;
                    if (spectralPierceEnv && (envCol.GetComponent<BreakableRock2D>() != null || envCol.GetComponent<BreakablePot2D>() != null))
                    {
                        continue;
                    }
                    beamLen = Mathf.Max(0.8f, envHits[e].distance);
                    break;
                }

                Vector3 beamEnd = spawnPos + (Vector3)(shotDir * beamLen);
                CosmicBeamEffect2D.SpawnBeam(spawnPos, beamEnd, beamOuter, beamInner, beamWidth, 0.28f);

                RaycastHit2D[] hits = Physics2D.CircleCastAll(spawnPos, 0.42f, shotDir, beamLen);
                for (int h = 0; h < hits.Length; h++)
                {
                    Collider2D col = hits[h].collider;
                    if (col == null || !col.CompareTag("Enemy")) continue;

                    if (col.TryGetComponent(out CosmicHealth enemyHealth))
                    {
                        enemyHealth.TakeDamage(damage);
                        InvokeDirectHitModules(activeModules, col, damage, col.transform.position);
                    }
                    if (col.TryGetComponent(out CosmicEnemyAI2D ai))
                    {
                        ai.ApplyKnockback(shotDir * 4.5f);
                    }
                    CosmicVFXSpawner.Instance?.SpawnHitSparks(col.transform.position, beamOuter);
                }

                if (starModule != null && starModule.starNodePrefab != null && Random.value <= starModule.spawnChance)
                {
                    Instantiate(starModule.starNodePrefab, beamEnd, Quaternion.identity);
                }
            }

            CosmicCamera2D.Instance?.Shake(0.16f, 0.1f);
        }

        private void FireRadialNovaAttack(
            HymnAttackData hymn,
            Vector3 center,
            int totalShots,
            float damage,
            bool isGoldenCrit,
            IReadOnlyList<ProjectileBehaviorModule> activeModules)
        {
            float novaRadius = Mathf.Max(2.8f, _stats.Reach * hymn.reachMultiplier * 0.42f) + Mathf.Min(1.5f, (totalShots - 1) * 0.22f);
            Color novaColor = isGoldenCrit ? new Color(1f, 0.85f, 0.25f, 1f) : hymn.beamTint;

            CosmicVFXSpawner.Instance?.SpawnBurst(center, novaColor, 20, 6.8f, 0.36f, 0.3f);
            CosmicCamera2D.Instance?.Shake(0.2f, 0.14f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, novaRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (!hits[i].CompareTag("Enemy")) continue;

                if (hits[i].TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                    InvokeDirectHitModules(activeModules, hits[i], damage, hits[i].transform.position);
                }
                if (hits[i].TryGetComponent(out CosmicEnemyAI2D ai))
                {
                    Vector2 push = ((Vector2)(hits[i].transform.position - center)).normalized;
                    ai.ApplyKnockback(push * 6.5f);
                }
                CosmicVFXSpawner.Instance?.SpawnHitSparks(hits[i].transform.position, novaColor);
            }
        }

        private void FireExplosiveOrbVolley(
            HymnAttackData hymn,
            Vector3 spawnPos,
            int totalShots,
            float startAngle,
            float spread,
            float damage,
            float speed,
            float lifetime,
            StarTearModule starModule,
            CosmicWispSwarmModule wispModule,
            IReadOnlyList<ProjectileBehaviorModule> activeModules)
        {
            GameObject prefab = hymn.projectilePrefab != null ? hymn.projectilePrefab : fallbackProjectilePrefab;
            if (prefab == null) return;

            for (int i = 0; i < totalShots; i++)
            {
                float angle = startAngle + (spread * i);
                Vector2 shotDir = RotateVector2(_aimDirection, angle);
                GameObject orbObj = Instantiate(prefab, spawnPos, Quaternion.identity);

                if (orbObj.TryGetComponent(out ExplosiveOrbProjectile2D orb))
                {
                    orb.starModule = starModule;
                    orb.wispModule = wispModule;
                    orb.Initialize(shotDir, speed, damage, lifetime, transform, activeModules);
                }
            }
        }

        private void InvokeDirectHitModules(IReadOnlyList<ProjectileBehaviorModule> modules, Collider2D target, float hitDamage, Vector3 hitPos)
        {
            if (modules == null) return;
            for (int m = 0; m < modules.Count; m++)
            {
                if (modules[m] != null)
                {
                    modules[m].OnDirectAttackHit(transform, target, hitDamage, hitPos);
                }
            }
        }

        private void UpdateMovementVisuals()
        {
            if (_spriteRenderer != null && Mathf.Abs(_aimDirection.x) > 0.08f)
            {
                _spriteRenderer.flipX = _aimDirection.x < 0f;
            }

            if (_isDashing)
            {
                transform.localScale = new Vector3(_baseScale.x * 1.18f, _baseScale.y * 0.84f, _baseScale.z);
                _dashGhostTimer -= Time.deltaTime;
                if (_dashGhostTimer <= 0f)
                {
                    _dashGhostTimer = 0.035f;
                    SpawnDashAfterimage();
                }
                return;
            }

            _dashGhostTimer = 0f;
            if (_moveInput.sqrMagnitude > 0.01f)
            {
                _walkBobPhase += Time.deltaTime * 14f;
                float pulse = Mathf.Sin(_walkBobPhase) * 0.08f;
                transform.localScale = new Vector3(_baseScale.x * (1f - pulse * 0.5f), _baseScale.y * (1f + pulse), _baseScale.z);
            }
            else
            {
                _walkBobPhase = 0f;
                transform.localScale = Vector3.Lerp(transform.localScale, _baseScale, Time.deltaTime * 18f);
            }
        }

        private void SpawnDashAfterimage()
        {
            if (_spriteRenderer == null || _spriteRenderer.sprite == null) return;

            GameObject ghost = new GameObject("SiblingDashGhost");
            ghost.transform.position = transform.position;
            ghost.transform.localScale = transform.localScale;
            SpriteRenderer gsr = ghost.AddComponent<SpriteRenderer>();
            gsr.sprite = _spriteRenderer.sprite;
            gsr.flipX = _spriteRenderer.flipX;
            gsr.sortingOrder = _spriteRenderer.sortingOrder - 1;
            Color c = _spriteRenderer.color;
            gsr.color = new Color(c.r, c.g, c.b, 0.55f);
            ghost.AddComponent<DashAfterimageFade>();
        }

        private sealed class DashAfterimageFade : MonoBehaviour
        {
            private SpriteRenderer _sr;
            private float _life = 0.16f;
            private float _startAlpha = 0.55f;

            private void Awake()
            {
                _sr = GetComponent<SpriteRenderer>();
                if (_sr != null) _startAlpha = _sr.color.a;
            }

            private void Update()
            {
                _life -= Time.deltaTime;
                if (_life <= 0f)
                {
                    Destroy(gameObject);
                    return;
                }
                if (_sr != null)
                {
                    Color c = _sr.color;
                    c.a = _startAlpha * (_life / 0.16f);
                    _sr.color = c;
                }
            }
        }

        private static Vector2 RotateVector2(Vector2 v, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
        }
    }
}
