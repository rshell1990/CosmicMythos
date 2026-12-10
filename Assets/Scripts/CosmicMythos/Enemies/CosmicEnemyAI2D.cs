using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 2D top-down Enemy and Miniboss AI state machine.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class CosmicEnemyAI2D : MonoBehaviour
    {
        public enum EnemyArchetype { VoidChaser, OrbitalCaster, RadialPulsar }
        public enum AIState { PursueOrStrafe, TelegraphAttack, ExecutingAttack, Recover }

        [Header("Archetype & Rank")]
        public EnemyArchetype archetype = EnemyArchetype.VoidChaser;
        public bool isMiniboss = false;
        public GameObject hymnDraftChestPrefab;

        [Header("Movement & Positioning")]
        public float moveSpeed = 4.2f;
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
        private float _stateTimer;
        private int _strafeSign = 1;
        private Vector2 _lungeDirection;
        private Vector2 _knockbackVelocity;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _strafeSign = Random.value > 0.5f ? 1 : -1;

            if (isMiniboss)
            {
                _health.onDeath.AddListener(OnMinibossDefeated);
            }
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _playerTarget = playerObj.transform;
            _stateTimer = Random.Range(0.5f, attackCooldown);
        }

        private void Update()
        {
            if (_playerTarget == null || !_playerTarget.gameObject.activeInHierarchy || Time.timeScale <= 0f) return;

            if (_knockbackVelocity.sqrMagnitude > 0.001f)
            {
                transform.position += (Vector3)(_knockbackVelocity * Time.deltaTime);
                _knockbackVelocity = Vector2.Lerp(_knockbackVelocity, Vector2.zero, Time.deltaTime * 12f);
            }

            Vector2 toPlayer = (Vector2)_playerTarget.position - (Vector2)transform.position;
            float distance = toPlayer.magnitude;
            Vector2 dirToPlayer = distance > 0.01f ? toPlayer / distance : Vector2.right;

            switch (_currentState)
            {
                case AIState.PursueOrStrafe:
                    HandleMovement(dirToPlayer, distance);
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
        }

        private void HandleMovement(Vector2 dirToPlayer, float distance)
        {
            if (archetype == EnemyArchetype.VoidChaser)
            {
                transform.position += (Vector3)(dirToPlayer * (moveSpeed * Time.deltaTime));
            }
            else if (archetype == EnemyArchetype.OrbitalCaster)
            {
                Vector2 moveDir = Vector2.zero;
                if (distance > preferredRange + 1.2f) moveDir += dirToPlayer;
                else if (distance < preferredRange - 1.2f) moveDir -= dirToPlayer;

                Vector2 strafeDir = new Vector2(-dirToPlayer.y, dirToPlayer.x) * _strafeSign;
                moveDir = (moveDir + strafeDir * 0.85f).normalized;

                transform.position += (Vector3)(moveDir * (moveSpeed * Time.deltaTime));
            }
            else if (archetype == EnemyArchetype.RadialPulsar)
            {
                transform.position += (Vector3)(dirToPlayer * (moveSpeed * 0.35f * Time.deltaTime));
            }
        }

        private void EnterTelegraph(Vector2 dirToPlayer)
        {
            _currentState = AIState.TelegraphAttack;
            _stateTimer = telegraphDuration;
            _lungeDirection = dirToPlayer;
        }

        private void ExecuteAttack(Vector2 dirToPlayer)
        {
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
        }

        private void FireSingleShot(Vector3 origin, Vector2 direction)
        {
            GameObject proj = Instantiate(enemyProjectilePrefab, origin, Quaternion.identity);
            if (proj.TryGetComponent(out EnemyProjectile2D ep))
            {
                ep.Initialize(direction, projectileSpeed, projectileDamage);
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
            if (hymnDraftChestPrefab != null)
            {
                Instantiate(hymnDraftChestPrefab, transform.position, Quaternion.identity);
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
