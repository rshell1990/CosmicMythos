using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style orbital shield familiar (Cube of Meat / First Tear of Death)
    /// that revolves around the player in 2D XY space, destroys EnemyProjectile2D shots,
    /// and deals periodic contact damage to enemies.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class OrbitalFamiliar2D : MonoBehaviour
    {
        [Header("Orbit Settings")]
        public Transform orbitCenter;
        public float orbitRadius = 1.65f;
        public float angularSpeedDegrees = 180f;
        public float initialAngleDegrees = 0f;

        [Header("Combat & Shielding")]
        public bool blockEnemyProjectiles = true;
        public float contactDamage = 6f;
        public float hitCooldownPerEnemy = 0.45f;

        private float _currentAngle;
        private readonly Dictionary<int, float> _lastHitTimeByEnemy = new Dictionary<int, float>();

        public void Initialize(Transform center, float startAngleDegrees, float radius = 1.65f)
        {
            orbitCenter = center;
            _currentAngle = startAngleDegrees;
            orbitRadius = radius;
            UpdateOrbitPosition();
        }

        void Awake()
        {
            CircleCollider2D col = GetComponent<CircleCollider2D>();
            col.isTrigger = true;
            _currentAngle = initialAngleDegrees;
        }

        void Update()
        {
            if (orbitCenter == null)
            {
                Destroy(gameObject);
                return;
            }

            _currentAngle = (_currentAngle + angularSpeedDegrees * Time.deltaTime) % 360f;
            UpdateOrbitPosition();
        }

        private void UpdateOrbitPosition()
        {
            float rad = _currentAngle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * orbitRadius;
            transform.position = orbitCenter.position + offset;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (blockEnemyProjectiles)
            {
                EnemyProjectile2D enemyShot = other.GetComponent<EnemyProjectile2D>();
                if (enemyShot != null)
                {
                    if (CosmicVFXSpawner.Instance != null)
                    {
                        CosmicVFXSpawner.Instance.SpawnHitSparks(other.transform.position, new Color(0.65f, 0.92f, 1f));
                    }
                    if (CosmicAudioManager.Instance != null)
                    {
                        CosmicAudioManager.Instance.PlayHit();
                    }
                    Destroy(enemyShot.gameObject);
                    return;
                }
            }

            TryDamageEnemy(other);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            TryDamageEnemy(other);
        }

        private void TryDamageEnemy(Collider2D other)
        {
            if (!other.CompareTag("Enemy")) return;

            CosmicHealth health = other.GetComponent<CosmicHealth>();
            if (health == null || health.isPlayer) return;

            int id = other.gameObject.GetInstanceID();
            float now = Time.time;
            if (_lastHitTimeByEnemy.TryGetValue(id, out float lastHit) && now - lastHit < hitCooldownPerEnemy)
            {
                return;
            }

            _lastHitTimeByEnemy[id] = now;
            float dmg = SiblingInventory.IsFamiliarEmpowered(orbitCenter) ? contactDamage * 1.65f : contactDamage;
            health.TakeDamage(dmg, ignoreIFrames: true);

            if (CosmicVFXSpawner.Instance != null)
            {
                CosmicVFXSpawner.Instance.SpawnHitSparks(other.transform.position, new Color(0.75f, 0.95f, 1f));
            }
        }
    }
}
