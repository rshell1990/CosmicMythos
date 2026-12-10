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
        private Camera _mainCam;

        private Vector2 _moveInput;
        private Vector2 _aimDirection = Vector2.right;
        private Vector2 _dashDirection;
        private Vector2 _knockbackVelocity;
        private float _fireCooldownTimer;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private bool _isDashing;
        private bool _arrowFireHeld;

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
            _mainCam = Camera.main;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            ReadMovementAndDashInput();
            UpdateAimDirection();
            HandleFiring();
        }

        private void FixedUpdate()
        {
            if (Time.timeScale <= 0f) return;

            if (_isDashing)
            {
                _rb.linearVelocity = _dashDirection * _stats.DashSpeed;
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
                _dashTimer = _stats.DashDuration;
                _dashCooldownTimer = dashCooldown;
                _dashDirection = _moveInput.sqrMagnitude > 0.01f ? _moveInput.normalized : _aimDirection;

                if (_health != null)
                {
                    _health.GrantTemporaryInvulnerability(_stats.DashIFrames);
                }

                CosmicAudioManager.Instance?.PlayDash();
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
                    FireHymnVolley(castHymn, wasCharged);
                    CosmicAudioManager.Instance?.PlayTear();
                    _fireCooldownTimer = recastDelay;
                }
            }
        }

        private void FireHymnVolley(HymnAttackData hymn, bool wasCharged)
        {
            GameObject prefab = hymn.projectilePrefab != null ? hymn.projectilePrefab : fallbackProjectilePrefab;
            if (prefab == null) return;

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            int totalShots = Mathf.Max(1, hymn.baseProjectilesPerCast) + _stats.ExtraProjectiles;
            if (wasCharged)
            {
                totalShots += _stats.ChargedMultishot;
            }

            float spread = hymn.spreadAngle;
            float startAngle = -spread * (totalShots - 1) * 0.5f;

            float shotDamage = _stats.Power * hymn.powerMultiplier;
            float shotSpeed = _stats.Velocity * hymn.velocityMultiplier;
            float shotLifetime = _stats.CalculateProjectileLifetime(hymn);

            var activeModules = _inventory != null ? _inventory.ActiveModules : null;
            bool spawnStars = false;
            if (activeModules != null)
            {
                for (int m = 0; m < activeModules.Count; m++)
                {
                    if (activeModules[m] is StarTearModule)
                    {
                        spawnStars = true;
                        break;
                    }
                }
            }

            Vector2 inheritedVel = (_rb != null ? _rb.linearVelocity : _moveInput * _stats.MoveSpeed) * tearMomentumFactor;

            for (int i = 0; i < totalShots; i++)
            {
                float angle = startAngle + (spread * i);
                Vector2 shotDir = RotateVector2(_aimDirection, angle);
                GameObject projObj = Instantiate(prefab, spawnPos, Quaternion.identity);

                if (projObj.TryGetComponent(out CosmicProjectile2D proj))
                {
                    proj.damage = shotDamage;
                    proj.speed = shotSpeed;
                    proj.lifetime = shotLifetime;
                    proj.projectilePrefab = prefab;
                    proj.Initialize(shotDir, _stats.SplitGenerations, spawnStars, activeModules, inheritedVel);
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
