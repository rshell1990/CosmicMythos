using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Chapter 2 Boss AI ("SOLARIS, THE BLINDING GRIEF"):
    /// Phase 1: Orbits arena center firing sweeping radial solar embers & aimed volleys.
    /// Phase 2 (<= 60% HP): Cracks open, enables SolarDarknessManager2D, and speeds up spiral volleys.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class SolarisBossAI2D : MonoBehaviour
    {
        [Header("Boss Identity")]
        public string bossDisplayName = "SOLARIS, THE BLINDING GRIEF";
        [Range(0.1f, 0.9f)] public float phase2HealthThreshold = 0.6f;

        [Header("Movement & Orbit")]
        public float orbitRadius = 2.2f;
        public float orbitSpeed = 0.9f;
        public float contactDamage = 15f;

        [Header("Attack Patterns")]
        public GameObject enemyProjectilePrefab;
        public float phase1AttackInterval = 1.65f;
        public float phase2AttackInterval = 1.05f;
        public float projectileSpeed = 8.5f;
        public float projectileDamage = 12f;
        public int radialProjectileCount = 12;

        [Header("Phase 2 Visuals & Star Safe Zones")]
        public Color phase2Tint = new Color(1f, 0.45f, 0.25f, 1f);
        public GameObject starNodePrefab;
        public float starRefreshInterval = 10f;

        private CosmicHealth _health;
        private SpriteRenderer _sr;
        private Transform _playerTarget;
        private Vector3 _arenaOrigin;
        private float _attackTimer;
        private float _starRefreshTimer;
        private float _spiralAngleOffset;
        private bool _isPhase2;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _sr = GetComponentInChildren<SpriteRenderer>();
            _arenaOrigin = transform.position;

            _health.onHealthChanged.AddListener(OnHealthChanged);
            _health.onDeath.AddListener(OnBossDefeated);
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
                phase1AttackInterval *= 0.85f;
                phase2AttackInterval *= 0.85f;
            }

            if (BossHealthBarUI.Instance != null)
            {
                BossHealthBarUI.Instance.BindBoss(bossDisplayName, _health);
            }

            _attackTimer = 1.0f;
        }

        private void Update()
        {
            if (_health.IsDead || Time.timeScale <= 0f) return;

            float speed = _isPhase2 ? orbitSpeed * 1.6f : orbitSpeed;
            float angle = Time.time * speed;
            Vector3 orbitOffset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle * 0.7f), 0f) * orbitRadius;
            transform.position = Vector3.Lerp(transform.position, _arenaOrigin + orbitOffset, Time.deltaTime * 3f);

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                ExecuteBossPattern();
                _attackTimer = _isPhase2 ? phase2AttackInterval : phase1AttackInterval;
            }

            if (_isPhase2 && starNodePrefab != null)
            {
                _starRefreshTimer -= Time.deltaTime;
                if (_starRefreshTimer <= 0f)
                {
                    _starRefreshTimer = starRefreshInterval;
                    Vector2 off = Random.insideUnitCircle.normalized * 2.3f;
                    Instantiate(starNodePrefab, _arenaOrigin + (Vector3)off, Quaternion.identity);
                }
            }
        }

        private void OnHealthChanged(float current, float max)
        {
            if (!_isPhase2 && max > 0f && (current / max) <= phase2HealthThreshold)
            {
                EnterPhase2();
            }
        }

        private void EnterPhase2()
        {
            _isPhase2 = true;
            if (_sr != null) _sr.color = phase2Tint;

            if (CosmicCamera2D.Instance != null)
            {
                CosmicCamera2D.Instance.Shake(0.35f, 0.3f);
            }

            SolarDarknessManager2D darkness = FindFirstObjectByType<SolarDarknessManager2D>();
            if (darkness != null)
            {
                darkness.SetDarknessActive(true);
            }

            if (starNodePrefab != null)
            {
                Instantiate(starNodePrefab, _arenaOrigin + Vector3.left * 2.4f, Quaternion.identity);
                Instantiate(starNodePrefab, _arenaOrigin + Vector3.right * 2.4f, Quaternion.identity);
                _starRefreshTimer = starRefreshInterval;
            }
        }

        private void ExecuteBossPattern()
        {
            if (enemyProjectilePrefab == null) return;

            int count = _isPhase2 ? radialProjectileCount + 4 : radialProjectileCount;
            float step = 360f / count;
            _spiralAngleOffset += _isPhase2 ? 18f : 12f;

            for (int i = 0; i < count; i++)
            {
                float deg = _spiralAngleOffset + (step * i);
                float rad = deg * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                SpawnEnemyProjectile(dir, projectileSpeed);
            }

            if (_playerTarget != null)
            {
                Vector2 toPlayer = ((Vector2)_playerTarget.position - (Vector2)transform.position).normalized;
                SpawnEnemyProjectile(toPlayer, projectileSpeed * 1.25f);
                if (_isPhase2)
                {
                    SpawnEnemyProjectile(Rotate(toPlayer, -14f), projectileSpeed * 1.25f);
                    SpawnEnemyProjectile(Rotate(toPlayer, 14f), projectileSpeed * 1.25f);
                }
            }
        }

        private void SpawnEnemyProjectile(Vector2 dir, float speed)
        {
            GameObject proj = Instantiate(enemyProjectilePrefab, transform.position, Quaternion.identity);
            if (proj.TryGetComponent(out EnemyProjectile2D ep))
            {
                ep.Initialize(dir, speed, projectileDamage);
            }
        }

        private void OnBossDefeated()
        {
            SolarDarknessManager2D darkness = FindFirstObjectByType<SolarDarknessManager2D>();
            if (darkness != null)
            {
                darkness.SetDarknessActive(false);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out CosmicHealth playerHealth))
            {
                playerHealth.TakeDamage(contactDamage);
            }
        }

        private static Vector2 Rotate(Vector2 v, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float c = Mathf.Cos(rad);
            float s = Mathf.Sin(rad);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }
    }
}
