using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style retractable floor spikes that toggle on a timer during combat
    /// and automatically retract safely once the parent room is cleared.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FloorSpikes2D : MonoBehaviour
    {
        [Header("Spike Rhythm")]
        public float cycleInterval = 2.0f;
        public bool startExtended = true;
        public bool retractWhenRoomCleared = true;

        [Header("Damage")]
        public float contactDamage = 10f;
        public float retriggerInterval = 0.65f;

        [Header("Visual Tints")]
        public Color extendedTint = new Color(0.95f, 0.95f, 1f, 1f);
        public Color retractedTint = new Color(0.32f, 0.32f, 0.45f, 0.45f);

        private SpriteRenderer _sr;
        private IslandCombatController2D _room;
        private bool _isExtended;
        private float _cycleTimer;
        private float _damageCooldown;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _sr = GetComponent<SpriteRenderer>();
            _room = GetComponentInParent<IslandCombatController2D>();
            _isExtended = startExtended;
            _cycleTimer = cycleInterval;
            ApplyVisualState();
        }

        private void Update()
        {
            if (_damageCooldown > 0f)
            {
                _damageCooldown -= Time.deltaTime;
            }

            if (retractWhenRoomCleared && _room != null && _room.currentState == IslandCombatController2D.RoomState.Cleared)
            {
                if (_isExtended)
                {
                    _isExtended = false;
                    ApplyVisualState();
                }
                return;
            }

            _cycleTimer -= Time.deltaTime;
            if (_cycleTimer <= 0f)
            {
                _cycleTimer = cycleInterval;
                _isExtended = !_isExtended;
                ApplyVisualState();
            }
        }

        private void ApplyVisualState()
        {
            if (_sr == null) return;
            _sr.color = _isExtended ? extendedTint : retractedTint;
            transform.localScale = _isExtended ? Vector3.one : new Vector3(0.82f, 0.82f, 1f);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!_isExtended || _damageCooldown > 0f) return;
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent(out CosmicHealth health))
            {
                if (health.isInvulnerable) return;
                health.TakeDamage(contactDamage, ignoreIFrames: false);
                _damageCooldown = retriggerInterval;
            }
        }
    }
}
