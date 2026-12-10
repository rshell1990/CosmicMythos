using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Procedural 2D laser/pillar beam effect (Isaac Brimstone / Shoop da Whoop feel)
    /// drawn with layered LineRenderers that flare brightly and fade out smoothly.
    /// </summary>
    public class CosmicBeamEffect2D : MonoBehaviour
    {
        private LineRenderer _outerBeam;
        private LineRenderer _innerCore;
        private float _duration;
        private float _timer;
        private float _outerStartWidth;
        private float _innerStartWidth;
        private Color _outerColor;
        private Color _innerColor;

        public static CosmicBeamEffect2D SpawnBeam(
            Vector3 startPos,
            Vector3 endPos,
            Color outerColor,
            Color innerColor,
            float width = 0.85f,
            float duration = 0.35f)
        {
            GameObject go = new GameObject("CosmicBeam2D");
            CosmicBeamEffect2D fx = go.AddComponent<CosmicBeamEffect2D>();
            fx.Initialize(startPos, endPos, outerColor, innerColor, width, duration);
            return fx;
        }

        private void Initialize(
            Vector3 startPos,
            Vector3 endPos,
            Color outerColor,
            Color innerColor,
            float width,
            float duration)
        {
            _duration = Mathf.Max(0.08f, duration);
            _timer = 0f;
            _outerStartWidth = width;
            _innerStartWidth = width * 0.42f;
            _outerColor = outerColor;
            _innerColor = innerColor;

            Material mat = new Material(Shader.Find("Sprites/Default"));

            _outerBeam = CreateLine("OuterGlow", mat, startPos, endPos, _outerStartWidth, outerColor, 1450);
            _innerCore = CreateLine("InnerCore", mat, startPos, endPos, _innerStartWidth, innerColor, 1460);
        }

        private LineRenderer CreateLine(
            string childName,
            Material mat,
            Vector3 startPos,
            Vector3 endPos,
            float width,
            Color color,
            int sortingOrder)
        {
            GameObject child = new GameObject(childName);
            child.transform.SetParent(transform, false);

            LineRenderer lr = child.AddComponent<LineRenderer>();
            lr.material = mat;
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.numCapVertices = 6;
            lr.sortingOrder = sortingOrder;
            lr.startWidth = width;
            lr.endWidth = width;
            lr.startColor = color;
            lr.endColor = color;
            lr.SetPosition(0, startPos);
            lr.SetPosition(1, endPos);
            return lr;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float t = Mathf.Clamp01(_timer / _duration);
            float easeOut = 1f - t;
            float widthPulse = (1f + Mathf.Sin(t * Mathf.PI) * 0.25f) * easeOut;

            if (_outerBeam != null)
            {
                _outerBeam.startWidth = _outerStartWidth * widthPulse;
                _outerBeam.endWidth = _outerStartWidth * widthPulse;
                Color c = _outerColor;
                c.a = _outerColor.a * easeOut;
                _outerBeam.startColor = c;
                _outerBeam.endColor = c;
            }

            if (_innerCore != null)
            {
                _innerCore.startWidth = _innerStartWidth * widthPulse;
                _innerCore.endWidth = _innerStartWidth * widthPulse;
                Color c = _innerColor;
                c.a = _innerColor.a * easeOut;
                _innerCore.startColor = c;
                _innerCore.endColor = c;
            }

            if (_timer >= _duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
