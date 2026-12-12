using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style homing Blue Fly equivalent ("Cosmic Wisp"):
    /// Buzzes around the Sibling when idle, then locks onto the nearest enemy
    /// in range and bursts for high contact damage.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class CosmicWispMinion2D : MonoBehaviour
    {
        [Header("Swarm & Homing")]
        public Transform ownerTransform;
        public float idleOrbitRadius = 1.15f;
        public float idleOrbitSpeed = 4.2f;
        public float seekRange = 11f;
        public float chaseSpeed = 12.5f;

        [Header("Damage")]
        public float baseDamage = 16f;
        public float powerScale = 1.5f;
        public Color sparkColor = new Color(0.55f, 0.92f, 1f, 1f);

        private float _orbitAngle;
        private float _scanTimer;
        private Transform _targetEnemy;
        private SiblingStats _ownerStats;
        private bool _detonated;

        public static void SpawnSwarm(GameObject wispPrefab, Transform owner, Vector3 origin, int count)
        {
            if (wispPrefab == null || owner == null) return;

            for (int i = 0; i < count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 0.45f;
                GameObject wispObj = Instantiate(wispPrefab, origin + (Vector3)offset, Quaternion.identity);
                CosmicWispMinion2D wisp = wispObj.GetComponent<CosmicWispMinion2D>();
                if (wisp == null) wisp = wispObj.AddComponent<CosmicWispMinion2D>();
                wisp.Initialize(owner, Random.Range(0f, 360f));
            }
        }

        public void Initialize(Transform owner, float startAngleDeg)
        {
            ownerTransform = owner;
            _ownerStats = owner != null ? owner.GetComponent<SiblingStats>() : null;
            _orbitAngle = startAngleDeg;
        }

        private void Awake()
        {
            GetComponent<CircleCollider2D>().isTrigger = true;
            _orbitAngle = Random.Range(0f, 360f);
        }

        private void Update()
        {
            if (_detonated || ownerTransform == null)
            {
                if (ownerTransform == null) Destroy(gameObject);
                return;
            }

            _scanTimer -= Time.deltaTime;
            if (_scanTimer <= 0f || _targetEnemy == null || !_targetEnemy.gameObject.activeInHierarchy)
            {
                _scanTimer = 0.16f;
                _targetEnemy = FindNearestEnemy();
            }

            if (_targetEnemy != null)
            {
                Vector3 toTarget = (_targetEnemy.position - transform.position).normalized;
                transform.position += toTarget * (chaseSpeed * Time.deltaTime);
            }
            else
            {
                _orbitAngle = (_orbitAngle + idleOrbitSpeed * 57.3f * Time.deltaTime) % 360f;
                float rad = _orbitAngle * Mathf.Deg2Rad;
                Vector3 buzzOffset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * idleOrbitRadius;
                Vector3 desired = ownerTransform.position + buzzOffset;
                transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 8f);
            }
        }

        private Transform FindNearestEnemy()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, seekRange);
            Transform best = null;
            float bestDistSqr = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                if (!hits[i].CompareTag("Enemy")) continue;
                if (!hits[i].TryGetComponent(out CosmicHealth hp) || hp.IsDead || hp.currentHealth <= 0f) continue;

                float d = (hits[i].transform.position - transform.position).sqrMagnitude;
                if (d < bestDistSqr)
                {
                    bestDistSqr = d;
                    best = hits[i].transform;
                }
            }

            return best;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_detonated || !other.CompareTag("Enemy")) return;

            CosmicHealth enemyHealth = other.GetComponent<CosmicHealth>();
            if (enemyHealth == null || enemyHealth.isPlayer || enemyHealth.IsDead) return;

            _detonated = true;
            float dmg = _ownerStats != null ? Mathf.Max(baseDamage, _ownerStats.Power * powerScale) : baseDamage;
            if (SiblingInventory.IsFamiliarEmpowered(ownerTransform)) dmg *= 1.65f;
            enemyHealth.TakeDamage(dmg, ignoreIFrames: true);

            CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, sparkColor);
            CosmicAudioManager.Instance?.PlayHit();
            Destroy(gameObject);
        }
    }
}
