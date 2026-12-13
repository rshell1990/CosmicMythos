using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 2D top-down Enemy and Miniboss AI state machine.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class CosmicEnemyAI2D : MonoBehaviour
    {
        public enum EnemyArchetype { VoidChaser, OrbitalCaster, RadialPulsar, SolarBomber, PhaseWeaver }
        public enum AIState { PursueOrStrafe, TelegraphAttack, ExecutingAttack, Recover }

        [Header("Archetype & Rank")]
        public EnemyArchetype archetype = EnemyArchetype.VoidChaser;
        public bool isMiniboss = false;
        public GameObject hymnDraftChestPrefab;

        [Header("Movement & Positioning")]
        public float moveSpeed = 4.2f;
        [HideInInspector] public float speedMultiplier = 1f;
        [HideInInspector] public bool isFeared = false;
        public float preferredRange = 7f;
        public float contactDamage = 12f;

        [Header("Attack & Projectile Settings")]
        public GameObject enemyProjectilePrefab;
        public Transform firePoint;
        public float attackCooldown = 2.2f;
        public float telegraphDuration = 0.55f;
        public float projectileSpeed = 9f;
        public float projectileDamage = 10f;
        public int radialOrFanCount = 6;

        private AIState _currentState = AIState.PursueOrStrafe;
        private Transform _playerTarget;
        private CosmicHealth _health;
        private SpriteRenderer _sr;
        private Color _baseColor = Color.white;
        private float _stateTimer;
        private int _strafeSign = 1;
        private Vector2 _lungeDirection;
        private Vector2 _knockbackVelocity;
        private Vector3 _roomAnchor;
        private Vector3 _baseScale = Vector3.one;
        private bool _hasDetonated;
        private float _spawnGraceTimer;
        private float _bobPhase;

        public float spawnGraceDuration = 0.45f;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _sr = GetComponentInChildren<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
            _baseScale = transform.localScale;
            _bobPhase = Random.Range(0f, Mathf.PI * 2f);
            _strafeSign = Random.value > 0.5f ? 1 : -1;
            _roomAnchor = transform.parent != null ? transform.parent.position : transform.position;
            _spawnGraceTimer = spawnGraceDuration;

            if (isMiniboss)
            {
                _health.onDeath.AddListener(OnMinibossDefeated);
            }
            if (archetype == EnemyArchetype.SolarBomber)
            {
                _health.onDeath.AddListener(DetonateSolarBomber);
            }
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _playerTarget = playerObj.transform;
            _stateTimer = Random.Range(0.5f, attackCooldown);
        }

        public void SetBaseTint(Color tint)
        {
            _baseColor = tint;
            if (_sr != null) _sr.color = tint;
        }

        public void SetBaseScale(Vector3 scale)
        {
            _baseScale = scale;
        }

        private void Update()
        {
            if (_playerTarget == null || !_playerTarget.gameObject.activeInHierarchy || Time.timeScale <= 0f) return;

            if (_spawnGraceTimer > 0f)
            {
                _spawnGraceTimer -= Time.deltaTime;
                float u = spawnGraceDuration > 0f ? 1f - Mathf.Clamp01(_spawnGraceTimer / spawnGraceDuration) : 1f;
                float pop = Mathf.Lerp(0.25f, 1f, Mathf.Sin(u * Mathf.PI * 0.5f));
                transform.localScale = _baseScale * pop;
                if (_sr != null)
                {
                    Color c = _baseColor;
                    c.a = _spawnGraceTimer > 0f ? (0.4f + Mathf.PingPong(Time.time * 4f, 0.55f)) : _baseColor.a;
                    _sr.color = c;
                }
                return;
            }

            if (_knockbackVelocity.sqrMagnitude > 0.001f)
            {
                transform.position += (Vector3)(_knockbackVelocity * Time.deltaTime);
                _knockbackVelocity = Vector2.Lerp(_knockbackVelocity, Vector2.zero, Time.deltaTime * 12f);
            }

            Transform activeTarget = (AstralDecoy2D.ActiveDecoy != null && Vector2.Distance(transform.position, AstralDecoy2D.ActiveDecoy.position) < 12f)
                ? AstralDecoy2D.ActiveDecoy
                : _playerTarget;

            Vector2 toPlayer = (Vector2)activeTarget.position - (Vector2)transform.position;
            float distance = toPlayer.magnitude;
            Vector2 dirToPlayer = distance > 0.01f ? toPlayer / distance : Vector2.right;

            switch (_currentState)
            {
                case AIState.PursueOrStrafe:
                    HandleMovement(dirToPlayer, distance);
                    if (isFeared) break;
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f) EnterTelegraph(dirToPlayer);
                    break;

                case AIState.TelegraphAttack:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f) ExecuteAttack(dirToPlayer);
                    break;

                case AIState.ExecutingAttack:
                    if (isMiniboss && archetype == EnemyArchetype.VoidChaser)
                    {
                        transform.position += (Vector3)(_lungeDirection * (moveSpeed * 2.6f * Time.deltaTime));
                    }

                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _currentState = AIState.Recover;
                        _stateTimer = isMiniboss ? 0.65f : 0.4f;
                    }
                    break;

                case AIState.Recover:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _currentState = AIState.PursueOrStrafe;
                        _stateTimer = attackCooldown;
                        if (Random.value < 0.35f) _strafeSign *= -1;
                    }
                    break;
            }

            UpdateEnemyVisuals(dirToPlayer);
            ClampInsideRoomBounds();
        }

        private void UpdateEnemyVisuals(Vector2 dirToPlayer)
        {
            if (_sr != null && Mathf.Abs(dirToPlayer.x) > 0.08f)
            {
                _sr.flipX = dirToPlayer.x < 0f;
            }

            if (_currentState == AIState.TelegraphAttack)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 28f);
                float swell = Mathf.Lerp(1.06f, 1.2f, pulse);
                transform.localScale = new Vector3(_baseScale.x * swell, _baseScale.y * (2.06f - swell), _baseScale.z);
                if (_sr != null)
                {
                    _sr.color = Color.Lerp(_baseColor, new Color(1f, 0.38f, 0.28f, 1f), 0.45f + pulse * 0.55f);
                }
                return;
            }

            if (_currentState == AIState.ExecutingAttack)
            {
                transform.localScale = new Vector3(_baseScale.x * 1.16f, _baseScale.y * 0.86f, _baseScale.z);
                return;
            }

            _bobPhase += Time.deltaTime * (archetype == EnemyArchetype.VoidChaser ? 12f : 8f);
            float bob = Mathf.Sin(_bobPhase) * 0.06f;
            transform.localScale = new Vector3(_baseScale.x * (1f - bob * 0.5f), _baseScale.y * (1f + bob), _baseScale.z);
        }

        private void ClampInsideRoomBounds()
        {
            Vector3 center = transform.parent != null ? transform.parent.position : _roomAnchor;
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, center.x - 5.9f, center.x + 5.9f);
            pos.y = Mathf.Clamp(pos.y, center.y - 4.1f, center.y + 4.1f);
            transform.position = pos;
        }

        private void HandleMovement(Vector2 dirToPlayer, float distance)
        {
            float effectiveSpeed = moveSpeed * speedMultiplier;
            if (isFeared)
            {
                transform.position += (Vector3)(-dirToPlayer * (effectiveSpeed * 0.78f * Time.deltaTime));
                return;
            }

            if (archetype == EnemyArchetype.VoidChaser)
            {
                transform.position += (Vector3)(dirToPlayer * (effectiveSpeed * Time.deltaTime));
            }
            else if (archetype == EnemyArchetype.OrbitalCaster)
            {
                Vector2 moveDir = Vector2.zero;
                if (distance > preferredRange + 1.2f) moveDir += dirToPlayer;
                else if (distance < preferredRange - 1.2f) moveDir -= dirToPlayer;

                Vector2 strafeDir = new Vector2(-dirToPlayer.y, dirToPlayer.x) * _strafeSign;
                moveDir = (moveDir + strafeDir * 0.85f).normalized;

                transform.position += (Vector3)(moveDir * (effectiveSpeed * Time.deltaTime));
            }
            else if (archetype == EnemyArchetype.RadialPulsar)
            {
                transform.position += (Vector3)(dirToPlayer * (effectiveSpeed * 0.35f * Time.deltaTime));
            }
            else if (archetype == EnemyArchetype.SolarBomber)
            {
                transform.position += (Vector3)(dirToPlayer * (effectiveSpeed * 1.22f * Time.deltaTime));
                if (distance <= 1.15f && _currentState == AIState.PursueOrStrafe)
                {
                    EnterTelegraph(dirToPlayer);
                    _stateTimer = 0.32f;
                }
            }
            else if (archetype == EnemyArchetype.PhaseWeaver)
            {
                Vector2 drift = new Vector2(-dirToPlayer.y, dirToPlayer.x) * _strafeSign;
                transform.position += (Vector3)(drift * (effectiveSpeed * 0.45f * Time.deltaTime));
            }
        }

        private void EnterTelegraph(Vector2 dirToPlayer)
        {
            _currentState = AIState.TelegraphAttack;
            _stateTimer = telegraphDuration;
            _lungeDirection = dirToPlayer;
            if (_sr != null) _sr.color = new Color(1f, 0.45f, 0.35f, 1f);
        }

        private void ExecuteAttack(Vector2 dirToPlayer)
        {
            if (_sr != null) _sr.color = _baseColor;
            _currentState = AIState.ExecutingAttack;
            _stateTimer = 0.35f;

            if (enemyProjectilePrefab == null) return;

            Vector3 spawnOrigin = firePoint != null ? firePoint.position : transform.position;

            if (isMiniboss)
            {
                FireFanVolley(spawnOrigin, dirToPlayer, radialOrFanCount, 55f);
                if (archetype != EnemyArchetype.VoidChaser)
                {
                    FireRadialRing(spawnOrigin, radialOrFanCount + 2);
                }
            }
            else if (archetype == EnemyArchetype.OrbitalCaster)
            {
                FireSingleShot(spawnOrigin, dirToPlayer);
            }
            else if (archetype == EnemyArchetype.RadialPulsar)
            {
                FireRadialRing(spawnOrigin, radialOrFanCount);
            }
            else if (archetype == EnemyArchetype.SolarBomber)
            {
                if (_playerTarget != null && Vector2.Distance(transform.position, _playerTarget.position) <= 1.8f)
                {
                    _health.TakeDamage(_health.maxHealth * 10f, ignoreIFrames: true);
                }
                else
                {
                    FireSingleShot(spawnOrigin, dirToPlayer);
                }
            }
            else if (archetype == EnemyArchetype.PhaseWeaver)
            {
                FireSingleShot(spawnOrigin, dirToPlayer, homingDegPerSec: 48f);
                BlinkAroundRoom();
            }
        }

        private void FireSingleShot(Vector3 origin, Vector2 direction, float homingDegPerSec = 0f)
        {
            GameObject proj = Instantiate(enemyProjectilePrefab, origin, Quaternion.identity, transform.parent);
            if (proj.TryGetComponent(out EnemyProjectile2D ep))
            {
                ep.Initialize(direction, projectileSpeed, projectileDamage);
                if (homingDegPerSec > 0f) ep.EnableHoming(homingDegPerSec);
            }
        }

        private void BlinkAroundRoom()
        {
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.75f, 0.55f, 1f), 8, 4f, 0.25f, 0.22f);
            Vector3 center = transform.parent != null ? transform.parent.position : _roomAnchor;
            Vector3 offset = new Vector3(Random.Range(-4.8f, 4.8f), Random.Range(-3.1f, 3.1f), 0f);
            transform.position = center + offset;
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.75f, 0.55f, 1f), 8, 4f, 0.25f, 0.22f);
        }

        private void DetonateSolarBomber()
        {
            if (_hasDetonated) return;
            _hasDetonated = true;

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnExplosionBurst(transform.position);
            CosmicCamera2D.Instance?.Shake(0.24f, 0.16f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2.7f);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit.gameObject == gameObject) continue;

                if (hit.CompareTag("Player") && hit.TryGetComponent(out CosmicHealth playerHp))
                {
                    playerHp.TakeDamage(15f);
                }
                else if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth otherEnemyHp))
                {
                    otherEnemyHp.TakeDamage(32f, ignoreIFrames: true);
                }
                else if (hit.TryGetComponent(out BreakableRock2D rock))
                {
                    rock.Shatter();
                }
                else if (hit.TryGetComponent(out BreakablePot2D pot))
                {
                    pot.BreakNow();
                }
                else if (hit.TryGetComponent(out SecretWallBarrier2D secretWall))
                {
                    secretWall.RevealSecretPassage();
                }
            }
        }

        private void FireFanVolley(Vector3 origin, Vector2 centerDir, int count, float totalSpreadAngle)
        {
            if (count <= 1)
            {
                FireSingleShot(origin, centerDir);
                return;
            }

            float startAngle = -totalSpreadAngle * 0.5f;
            float step = totalSpreadAngle / (count - 1);

            for (int i = 0; i < count; i++)
            {
                Vector2 shotDir = RotateVector2(centerDir, startAngle + step * i);
                FireSingleShot(origin, shotDir);
            }
        }

        private void FireRadialRing(Vector3 origin, int count)
        {
            float step = 360f / Mathf.Max(1, count);
            for (int i = 0; i < count; i++)
            {
                Vector2 shotDir = RotateVector2(Vector2.right, step * i);
                FireSingleShot(origin, shotDir);
            }
        }

        public void ApplyKnockback(Vector2 impulse)
        {
            if (isMiniboss) impulse *= 0.35f;
            _knockbackVelocity += impulse;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_spawnGraceTimer > 0f) return;
            if (other.CompareTag("Player") && other.TryGetComponent(out CosmicHealth playerHealth))
            {
                bool wasInvuln = playerHealth.isInvulnerable;
                playerHealth.TakeDamage(contactDamage);
                if (!wasInvuln && other.TryGetComponent(out SiblingController2D sibling))
                {
                    Vector2 push = ((Vector2)other.transform.position - (Vector2)transform.position).normalized;
                    sibling.ApplyKnockback(push * 6f);
                }
            }
        }

        private void OnMinibossDefeated()
        {
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(1f, 0.82f, 0.32f), 20, 6f, 0.42f, 0.34f);
            CosmicCamera2D.Instance?.Shake(0.22f, 0.16f);
            CosmicModalUIController.Instance?.ShowPickupBanner("MINIBOSS VANQUISHED", "Open the Hymn Chest to claim a new Verse!");
            if (hymnDraftChestPrefab != null)
            {
                Instantiate(hymnDraftChestPrefab, transform.position, Quaternion.identity, transform.parent);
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
