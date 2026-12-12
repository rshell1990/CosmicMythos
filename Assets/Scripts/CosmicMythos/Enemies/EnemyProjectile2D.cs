using UnityEngine;

namespace CosmicMythos
{
    public class EnemyProjectile2D : MonoBehaviour
    {
        private Vector2 _dir;
        private float _speed;
        private float _damage;
        private float _lifeTimer = 4f;
        private float _homingTurnDegPerSec;
        private Transform _homingTarget;

        public void Initialize(Vector2 direction, float speed, float damage)
        {
            _dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _speed = speed;
            _damage = damage;

            float angleDeg = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
        }

        public void EnableHoming(float turnDegreesPerSec)
        {
            _homingTurnDegPerSec = turnDegreesPerSec;
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _homingTarget = p.transform;

            if (TryGetComponent(out SpriteRenderer sr))
            {
                sr.color = new Color(0.92f, 0.35f, 1f, 1f);
            }
        }

        private void Update()
        {
            if (_homingTurnDegPerSec > 0f && _homingTarget != null && _homingTarget.gameObject.activeInHierarchy)
            {
                Vector2 desired = ((Vector2)_homingTarget.position - (Vector2)transform.position);
                if (desired.sqrMagnitude > 0.01f)
                {
                    float currentAngle = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
                    float targetAngle = Mathf.Atan2(desired.y, desired.x) * Mathf.Rad2Deg;
                    float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, _homingTurnDegPerSec * Time.deltaTime);
                    _dir = new Vector2(Mathf.Cos(nextAngle * Mathf.Deg2Rad), Mathf.Sin(nextAngle * Mathf.Deg2Rad));
                    transform.rotation = Quaternion.Euler(0f, 0f, nextAngle);
                }
            }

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
