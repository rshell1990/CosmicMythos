using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Procedural glowing aura ring drawn around the player whenever
    /// CosmicHealth.mantleShieldActive is true (Holy Mantle indicator).
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class MantleShieldHalo2D : MonoBehaviour
    {
        public float haloRadius = 0.62f;
        public Color haloColor = new Color(0.55f, 0.94f, 1f, 0.72f);
        public int segments = 24;

        private CosmicHealth _health;
        private LineRenderer _ring;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();

            GameObject ringObj = new GameObject("MantleShieldHaloRing");
            ringObj.transform.SetParent(transform, false);
            _ring = ringObj.AddComponent<LineRenderer>();
            _ring.material = new Material(Shader.Find("Sprites/Default"));
            _ring.useWorldSpace = false;
            _ring.loop = true;
            _ring.positionCount = segments;
            _ring.startWidth = 0.055f;
            _ring.endWidth = 0.055f;
            _ring.sortingOrder = 1020;

            RebuildCircle(haloRadius);
            _ring.enabled = false;
        }

        private void RebuildCircle(float radius)
        {
            for (int i = 0; i < segments; i++)
            {
                float angle = (Mathf.PI * 2f / segments) * i;
                _ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
            }
        }

        private void LateUpdate()
        {
            if (_ring == null || _health == null) return;

            bool active = _health.mantleShieldActive && !_health.IsDead;
            _ring.enabled = active;
            if (!active) return;

            float pulse = 0.72f + Mathf.Sin(Time.time * 5.2f) * 0.2f;
            Color c = haloColor;
            c.a = haloColor.a * pulse;
            _ring.startColor = c;
            _ring.endColor = c;
            _ring.transform.Rotate(0f, 0f, 35f * Time.deltaTime);
        }
    }
}
