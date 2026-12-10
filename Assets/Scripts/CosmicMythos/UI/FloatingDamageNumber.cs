using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Crisp pixel-style floating damage number that pops upward and fades out.
    /// </summary>
    public class FloatingDamageNumber : MonoBehaviour
    {
        public TextMeshPro textMesh;
        public float floatSpeed = 1.6f;
        public float lifetime = 0.75f;
        public float popScaleMultiplier = 1.25f;

        private float _timer;
        private Color _startColor;
        private Vector3 _drift;

        public void Initialize(float amount, Color color)
        {
            if (textMesh == null) textMesh = GetComponentInChildren<TextMeshPro>();
            if (textMesh != null)
            {
                textMesh.text = Mathf.Max(1, Mathf.RoundToInt(amount)).ToString();
                textMesh.color = color;
                _startColor = color;
            }

            _drift = new Vector3(Random.Range(-0.45f, 0.45f), floatSpeed, 0f);
            transform.localScale = Vector3.one * popScaleMultiplier;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float progress = Mathf.Clamp01(_timer / lifetime);

            transform.position += _drift * Time.deltaTime;
            _drift.y = Mathf.Lerp(floatSpeed, 0.2f, progress);

            float scale = Mathf.Lerp(popScaleMultiplier, 0.9f, progress);
            transform.localScale = Vector3.one * scale;

            if (textMesh != null)
            {
                Color c = _startColor;
                c.a = Mathf.Lerp(1f, 0f, progress * progress);
                textMesh.color = c;
            }

            if (_timer >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
