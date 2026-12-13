using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Multi-archetype Floor Boss AI for Death (The Fractured Echo), Elements (The Unformed Choir),
    /// Fate (The Weaver of Threads), and Dreams (The Mirror of Longing).
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class GodAspectBossAI2D : MonoBehaviour
    {
        [Header("Boss Identity")]
        public string bossDisplayName = "THE FRACTURED ECHO";
        public GodAspect godAspect = GodAspect.Death;

        [Header("Movement & Combat")]
        public float moveSpeed = 2.6f;
        public float attackInterval = 1.55f;
        public float contactDamage = 14f;
        public GameObject enemyProjectilePrefab;
        public GameObject summonMinionPrefab;
        public float projectileSpeed = 8.5f;
        public float projectileDamage = 12f;

        private CosmicHealth _health;
        private Transform _playerTarget;
        private Vector3 _arenaOrigin;
        private float _attackTimer = 1.1f;
        private int _patternIndex;
        private bool _phase2Triggered;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _arenaOrigin = transform.position;
            _health.onHealthChanged.AddListener(OnHealthChanged);
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) _playerTarget = player.transform;

            float totalScale = CosmicRunManager.GetScaledBossHealthMultiplier(out bool isFinalClimax);
            if (totalScale > 1.01f && _health != null)
            {
                _health.maxHealth *= totalScale;
                _health.currentHealth = _health.maxHealth;
            }
            if (isFinalClimax)
            {
                bossDisplayName += " — HEART OF ~";
                attackInterval *= 0.85f;
            }

            if (BossHealthBarUI.Instance != null)
            {
                BossHealthBarUI.Instance.BindBoss(bossDisplayName, _health);
            }
        }

        private void Update()
        {
            if (_health.IsDead || Time.timeScale <= 0f) return;

            UpdateMovement();

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                ExecuteAspectAttack();
                _patternIndex++;
                _attackTimer = _phase2Triggered ? attackInterval * 0.72f : attackInterval;
            }
        }

        private void UpdateMovement()
        {
            if (_playerTarget == null) return;

            float t = Time.time * (godAspect == GodAspect.Fate ? 1.4f : 0.85f);
            Vector3 patrol = _arenaOrigin + new Vector3(Mathf.Cos(t) * 2.4f, Mathf.Sin(t * 1.3f) * 1.6f, 0f);
            transform.position = Vector3.MoveTowards(transform.position, patrol, moveSpeed * Time.deltaTime);
        }

        private void OnHealthChanged(float current, float max)
        {
            if (_phase2Triggered || max <= 0f || (current / max) > 0.5f) return;
            _phase2Triggered = true;

            if (CosmicCamera2D.Instance != null)
            {
                CosmicCamera2D.Instance.Shake(0.3f, 0.25f);
            }

            CosmicVFXSpawner.Instance?.SpawnExplosionBurst(transform.position);
            FireRing(12, 15f, projectileSpeed);

            if (summonMinionPrefab != null)
            {
                SpawnMinionNearSelf();
            }
        }

        private void ExecuteAspectAttack()
        {
            if (enemyProjectilePrefab == null) return;

            Vector2 toPlayer = _playerTarget != null
                ? ((Vector2)_playerTarget.position - (Vector2)transform.position).normalized
                : Vector2.right;

            switch (godAspect)
            {
                case GodAspect.Death:
                    FireRing(10, _patternIndex * 18f, projectileSpeed * 0.9f);
                    if (_phase2Triggered) FireFan(toPlayer, 3, 28f, projectileSpeed * 1.15f);
                    break;

                case GodAspect.Elements:
                    int stance = _patternIndex % 4;
                    if (stance == 0) FireRing(12, 0f, projectileSpeed * 0.85f);
                    else if (stance == 1) FireFan(toPlayer, 5, 48f, projectileSpeed * 1.1f);
                    else if (stance == 2) FireRing(4, 45f * _patternIndex, projectileSpeed * 1.25f);
                    else FireFan(toPlayer, 3, 20f, projectileSpeed * 1.35f);
                    break;

                case GodAspect.Fate:
                    FireFan(toPlayer, _phase2Triggered ? 5 : 3, 22f, projectileSpeed * 1.45f);
                    if (_patternIndex % 2 == 0) FireRing(8, 22.5f, projectileSpeed);
                    break;

                case GodAspect.Dreams:
                    FireRing(8, _patternIndex * 25f, projectileSpeed * 0.75f);
                    if (_patternIndex % 3 == 0 && summonMinionPrefab != null)
                    {
                        SpawnMinionNearSelf();
                    }
                    break;

                default:
                    FireRing(10, _patternIndex * 15f, projectileSpeed);
                    break;
            }
        }

        private void SpawnMinionNearSelf()
        {
            if (summonMinionPrefab == null) return;
            Vector2 offset = Random.insideUnitCircle.normalized * 1.2f;
            IslandCombatController2D room = GetComponentInParent<IslandCombatController2D>();
            Transform parent = room != null ? room.transform : transform.parent;
            GameObject minion = Instantiate(summonMinionPrefab, (Vector2)transform.position + offset, Quaternion.identity, parent);
            if (room != null) room.RegisterSpawnedEnemy(minion);
        }

        private void FireRing(int count, float angleOffsetDeg, float speed)
        {
            float step = 360f / Mathf.Max(1, count);
            for (int i = 0; i < count; i++)
            {
                float rad = (angleOffsetDeg + step * i) * Mathf.Deg2Rad;
                SpawnShot(new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)), speed);
            }
        }

        private void FireFan(Vector2 centerDir, int count, float totalSpreadDeg, float speed)
        {
            if (count <= 1)
            {
                SpawnShot(centerDir, speed);
                return;
            }

            float start = -totalSpreadDeg * 0.5f;
            float step = totalSpreadDeg / (count - 1);
            for (int i = 0; i < count; i++)
            {
                float rad = (start + step * i) * Mathf.Deg2Rad;
                float c = Mathf.Cos(rad);
                float s = Mathf.Sin(rad);
                Vector2 dir = new Vector2(centerDir.x * c - centerDir.y * s, centerDir.x * s + centerDir.y * c);
                SpawnShot(dir, speed);
            }
        }

        private void SpawnShot(Vector2 dir, float speed)
        {
            GameObject proj = Instantiate(enemyProjectilePrefab, transform.position, Quaternion.identity, transform.parent);
            if (proj.TryGetComponent(out EnemyProjectile2D ep))
            {
                ep.Initialize(dir, speed, projectileDamage);
                if (_phase2Triggered && (godAspect == GodAspect.Fate || godAspect == GodAspect.Dreams))
                {
                    ep.EnableHoming(55f);
                }
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out CosmicHealth playerHealth))
            {
                playerHealth.TakeDamage(contactDamage);
            }
        }
    }
}
