using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Short-lived toxic void cloud spawned by BlightCloudModule (Isaac Mysterious Liquid feel).
    /// Deals periodic poison damage to enemies inside its radius and fades out cleanly.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BlightCloudHazard2D : MonoBehaviour
    {
        public float lifetime = 2.6f;
        public float damagePerTick = 5.5f;
        public float tickInterval = 0.35f;

        private float _age;
        private float _tickTimer;
        private SpriteRenderer _sr;
        private Color _baseColor = Color.white;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_tickTimer > 0f) _tickTimer -= Time.deltaTime;

            if (_sr != null)
            {
                float alpha = Mathf.Clamp01(1f - (_age / lifetime));
                _sr.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, _baseColor.a * alpha);
            }

            if (_age >= lifetime)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_tickTimer > 0f || !other.CompareTag("Enemy")) return;

            if (other.TryGetComponent(out CosmicHealth enemyHp) && !enemyHp.IsDead)
            {
                enemyHp.TakeDamage(damagePerTick, ignoreIFrames: true);
                _tickTimer = tickInterval;
            }
        }
    }
}
