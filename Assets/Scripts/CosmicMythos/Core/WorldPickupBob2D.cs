using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Subtle vertical floating bob for world pickups, chests, pedestals, and portals,
    /// with optional Isaac-style close-range pickup magnetism for consumables.
    /// </summary>
    public class WorldPickupBob2D : MonoBehaviour
    {
        public float bobAmplitude = 0.08f;
        public float bobSpeed = 3.0f;

        [Header("Consumable Magnetism")]
        public bool magnetizeToPlayer = false;
        public float magnetRadius = 2.1f;
        public float magnetSpeed = 6.2f;
        public float magnetDelay = 0.35f;

        private Vector3 _baseLocalPos;
        private float _phase;
        private float _age;
        private Transform _player;
        private CosmicHealth _playerHealth;
        private HealthPickup2D _healthPickup;
        private SoulFirePickup2D _soulFirePickup;

        private void Awake()
        {
            _healthPickup = GetComponent<HealthPickup2D>();
            _soulFirePickup = GetComponent<SoulFirePickup2D>();
        }

        private void Start()
        {
            _baseLocalPos = transform.localPosition;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            _age += Time.deltaTime;

            if (magnetizeToPlayer && _age >= magnetDelay && TryPullTowardPlayer())
            {
                _baseLocalPos = transform.localPosition;
            }

            Vector3 p = _baseLocalPos;
            p.y += Mathf.Sin((Time.time * bobSpeed) + _phase) * bobAmplitude;
            transform.localPosition = p;
        }

        private bool TryPullTowardPlayer()
        {
            if (_player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p == null) return false;
                _player = p.transform;
                _playerHealth = p.GetComponent<CosmicHealth>();
            }

            if (!_player.gameObject.activeInHierarchy) return false;
            if (_healthPickup != null && _playerHealth != null && _playerHealth.currentHealth >= _playerHealth.maxHealth) return false;
            if (_soulFirePickup != null && _playerHealth != null && _playerHealth.soulFire >= _playerHealth.maxSoulFire) return false;

            Vector3 delta = _player.position - transform.position;
            float dist = delta.magnitude;
            if (dist > magnetRadius || dist < 0.05f) return false;

            transform.position += delta.normalized * (magnetSpeed * Time.deltaTime);
            return true;
        }
    }
}
