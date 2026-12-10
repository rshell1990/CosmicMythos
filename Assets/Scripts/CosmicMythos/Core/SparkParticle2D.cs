using UnityEngine;

namespace CosmicMythos
{
    public class SparkParticle2D : MonoBehaviour
    {
        private Vector2 _velocity;
        private float _lifetime;
        private float _timer;
        private Color _startColor;
        private SpriteRenderer _sr;

        public void Initialize(Vector2 velocity, float lifetime, Color color)
        {
            _velocity = velocity;
            _lifetime = Mathf.Max(0.05f, lifetime);
            _startColor = color;
            _sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float t = Mathf.Clamp01(_timer / _lifetime);

            transform.position += (Vector3)(_velocity * Time.deltaTime);
            _velocity = Vector2.Lerp(_velocity, Vector2.zero, Time.deltaTime * 6f);

            if (_sr != null)
            {
                Color c = _startColor;
                c.a = 1f - t;
                _sr.color = c;
            }

            if (_timer >= _lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
