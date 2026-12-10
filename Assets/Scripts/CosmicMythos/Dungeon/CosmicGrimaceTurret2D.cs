using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style Stone Grimace corner turret:
    /// Fires timed EnemyProjectile2D shots along fixed or player-aimed vectors
    /// while the room is locked in combat, and goes dormant when the room clears.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CosmicGrimaceTurret2D : MonoBehaviour
    {
        [Header("Turret Targeting")]
        public GameObject enemyProjectilePrefab;
        public bool aimAtPlayer = true;
        public Vector2 fixedDirection = Vector2.down;

        [Header("Firing Cadence")]
        public float fireInterval = 2.4f;
        public float telegraphDuration = 0.35f;
        public float projectileSpeed = 8.5f;
        public float projectileDamage = 10f;

        private IslandCombatController2D _room;
        private SpriteRenderer _sr;
        private Color _baseColor = Color.white;
        private Transform _playerTarget;
        private float _timer;
        private bool _telegraphing;

        private void Awake()
        {
            gameObject.tag = "Environment";
            _room = GetComponentInParent<IslandCombatController2D>();
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
            _timer = fireInterval * 0.65f;
        }

        private void Start()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _playerTarget = p.transform;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || enemyProjectilePrefab == null) return;
            if (_room != null && _room.currentState != IslandCombatController2D.RoomState.LockedInCombat)
            {
                ResetTint();
                return;
            }

            _timer -= Time.deltaTime;
            if (!_telegraphing && _timer <= telegraphDuration)
            {
                _telegraphing = true;
                if (_sr != null) _sr.color = new Color(1f, 0.45f, 0.35f, 1f);
            }

            if (_timer <= 0f)
            {
                FireShot();
                _timer = fireInterval;
                _telegraphing = false;
                ResetTint();
            }
        }

        private void FireShot()
        {
            Vector2 dir = fixedDirection.sqrMagnitude > 0.001f ? fixedDirection.normalized : Vector2.down;
            if (aimAtPlayer && _playerTarget != null && _playerTarget.gameObject.activeInHierarchy)
            {
                Vector2 toPlayer = (Vector2)(_playerTarget.position - transform.position);
                if (toPlayer.sqrMagnitude > 0.01f) dir = toPlayer.normalized;
            }

            GameObject proj = Instantiate(enemyProjectilePrefab, transform.position + (Vector3)(dir * 0.55f), Quaternion.identity, transform.parent);
            if (proj.TryGetComponent(out EnemyProjectile2D ep))
            {
                ep.Initialize(dir, projectileSpeed, projectileDamage);
            }
        }

        private void ResetTint()
        {
            if (_sr != null) _sr.color = _baseColor;
        }
    }
}
