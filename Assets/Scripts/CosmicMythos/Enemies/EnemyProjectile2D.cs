using UnityEngine;

namespace CosmicMythos
{
    public class EnemyProjectile2D : MonoBehaviour
    {
        private Vector2 _dir;
        private float _speed;
        private float _damage;
        private float _lifeTimer = 4f;

        public void Initialize(Vector2 direction, float speed, float damage)
        {
            _dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _speed = speed;
            _damage = damage;

            float angleDeg = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
        }

        private void Update()
        {
            transform.position += (Vector3)(_dir * (_speed * Time.deltaTime));
            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out CosmicHealth playerHealth))
            {
                playerHealth.TakeDamage(_damage);
                Destroy(gameObject);
            }
            else if (other.CompareTag("Environment"))
            {
                Destroy(gameObject);
            }
        }
    }
}
