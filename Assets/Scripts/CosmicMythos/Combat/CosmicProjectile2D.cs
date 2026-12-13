using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Top-down 2D projectile supporting exact Reach lifetime, 2->4->8->16->32 splits,
    /// and modular Relic/Blessing behavior hooks.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CosmicProjectile2D : MonoBehaviour
    {
        [Header("Base Stats")]
        public float speed = 16f;
        public float damage = 10f;
        public float lifetime = 0.625f;
        public float knockbackForce = 3.2f;

        [Header("Story Synergies (Chapter 1 & 2)")]
        public int splitGeneration = 0;      // 0 -> 1(2) -> 2(4) -> 3(8) -> 4(16) -> 5(32)
        public int maxSplitGeneration = 5;   // Caps at 32 pieces
        public bool leaveStarOnExpire = false;
        public int pierceRemaining = 0;
        public int wallBouncesRemaining = 0;
        public bool ignoresObstacles = false;
        public GameObject starNodePrefab;
        public GameObject projectilePrefab;
        [HideInInspector] public Transform ownerTransform;

        private Vector2 _direction;
        private Vector2 _inheritedVelocity;
        private float _timer;
        private float _auraTimer;
        private bool _hasExpired;
        private readonly List<ProjectileBehaviorModule> _modules = new List<ProjectileBehaviorModule>();
        private readonly HashSet<Collider2D> _hitEnemies = new HashSet<Collider2D>();

        public Vector2 Direction => _direction;
        public float ElapsedRatio => lifetime > 0f ? Mathf.Clamp01(_timer / lifetime) : 0f;

        public void ResetHitHistory() => _hitEnemies.Clear();

        public bool ConsumeAuraTick(float interval)
        {
            _auraTimer += Time.deltaTime;
            if (_auraTimer < interval) return false;
            _auraTimer = 0f;
            return true;
        }

        public void SetDirection(Vector2 newDir)
        {
            if (newDir.sqrMagnitude < 0.0001f) return;
            _direction = newDir.normalized;
            float angleDeg = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
        }

        public void Initialize(
            Vector2 dir,
            int generation,
            bool spawnStars,
            IReadOnlyList<ProjectileBehaviorModule> activeModules = null,
            Vector2 inheritedVelocity = default)
        {
            _direction = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
            _inheritedVelocity = inheritedVelocity;
            splitGeneration = generation;
            leaveStarOnExpire = spawnStars;
            _timer = 0f;
            _auraTimer = 0f;
            _hasExpired = false;
            _hitEnemies.Clear();

            _modules.Clear();
            if (activeModules != null)
            {
                for (int i = 0; i < activeModules.Count; i++)
                {
                    if (activeModules[i] != null) _modules.Add(activeModules[i]);
                }
            }

            // Scale down across splits (2..32) while visibly growing with higher Power
            float powerSizeMult = Mathf.Clamp(0.84f + (damage / 48f) * 0.42f, 0.78f, 1.85f);
            float scale = Mathf.Pow(0.84f, splitGeneration) * powerSizeMult;
            transform.localScale = Vector3.one * scale;

            float angleDeg = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);

            for (int i = 0; i < _modules.Count; i++)
            {
                _modules[i].OnProjectileSpawn(this);
            }
        }

        private void Update()
        {
            Vector2 velocity = (_direction * speed) + _inheritedVelocity;
            transform.position += (Vector3)(velocity * Time.deltaTime);
            _timer += Time.deltaTime;

            for (int i = 0; i < _modules.Count; i++)
            {
                _modules[i].OnProjectileUpdate(this);
            }

            if (_timer >= lifetime)
            {
                ExpireProjectile();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_hasExpired) return;

            if (other.CompareTag("Enemy"))
            {
                if (!_hitEnemies.Add(other)) return;

                if (other.TryGetComponent(out CosmicHealth enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                }

                CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, new Color(0.45f, 0.95f, 1f, 1f));

                if (knockbackForce > 0f && other.TryGetComponent(out CosmicEnemyAI2D enemyAI))
                {
                    enemyAI.ApplyKnockback(_direction * knockbackForce);
                }

                for (int i = 0; i < _modules.Count; i++)
                {
                    _modules[i].OnProjectileHit(this, other);
                }

                if (SiblingInventory.ShowAllEnemyHealthBars && Random.value <= 0.15f)
                {
                    if (Random.value > 0.5f) CosmicStatusEffects2D.ApplyBurn(other.gameObject, Mathf.Max(2f, damage * 0.25f), 2.5f);
                    else CosmicStatusEffects2D.ApplyChill(other.gameObject, 0.7f, 2.2f);
                }

                TrySplit();

                if (pierceRemaining > 0)
                {
                    pierceRemaining--;
                    return;
                }

                ExpireProjectile();
            }
            else if (other.CompareTag("Environment"))
            {
                if (other.TryGetComponent(out VolatileCoreProp2D volatileCore))
                {
                    volatileCore.TakeTearHit();
                }

                if (ignoresObstacles && (other.GetComponent<BreakableRock2D>() != null || other.GetComponent<BreakablePot2D>() != null))
                {
                    return;
                }

                if (other.TryGetComponent(out BreakablePot2D pot))
                {
                    pot.TakeTearHit();
                }

                if (wallBouncesRemaining > 0)
                {
                    wallBouncesRemaining--;
                    ResetHitHistory();
                    Vector2 closest = other.ClosestPoint(transform.position);
                    Vector2 normal = ((Vector2)transform.position - closest);
                    if (normal.sqrMagnitude < 0.0001f) normal = -_direction;
                    SetDirection(Vector2.Reflect(_direction, normal.normalized));
                    _inheritedVelocity = Vector2.zero;
                    return;
                }

                ExpireProjectile();
            }
        }

        public void TrySplit()
        {
            if (splitGeneration >= maxSplitGeneration) return;

            GameObject prefabToSpawn = projectilePrefab != null ? projectilePrefab : gameObject;
            float[] angles = { -25f, 25f };

            foreach (float angle in angles)
            {
                Vector2 splitDir = RotateVector2(_direction, angle);
                GameObject shard = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);

                if (shard.TryGetComponent(out CosmicProjectile2D proj))
                {
                    proj.damage = damage * 0.65f;
                    proj.speed = speed;
                    proj.lifetime = lifetime * 0.7f;
                    proj.projectilePrefab = prefabToSpawn;
                    proj.starNodePrefab = starNodePrefab;
                    proj.ownerTransform = ownerTransform;
                    proj.Initialize(splitDir, splitGeneration + 1, leaveStarOnExpire, _modules);
                }
            }
        }

        private void ExpireProjectile()
        {
            if (_hasExpired) return;
            _hasExpired = true;

            for (int i = 0; i < _modules.Count; i++)
            {
                _modules[i].OnProjectileExpire(this);
            }

            if (leaveStarOnExpire && starNodePrefab != null)
            {
                Instantiate(starNodePrefab, transform.position, Quaternion.identity);
            }

            CosmicVFXSpawner.Instance?.SpawnTearSplash(transform.position, new Color(0.55f, 0.92f, 1f, 0.9f));
            Destroy(gameObject);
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
