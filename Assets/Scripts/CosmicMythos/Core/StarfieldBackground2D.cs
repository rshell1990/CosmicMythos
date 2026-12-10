using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Spawns a twinkling pixel-art starfield in the cosmic void behind all floating islands.
    /// </summary>
    public class StarfieldBackground2D : MonoBehaviour
    {
        public Sprite starSprite;
        public int starCount = 180;
        public Vector2 fieldSize = new Vector2(180f, 180f);
        [Range(0f, 1f)] public float parallaxFollow = 0.25f;

        private Transform _camTransform;
        private Vector3 _initialOffset;

        private void Start()
        {
            Camera cam = Camera.main;
            if (cam != null) _camTransform = cam.transform;
            _initialOffset = transform.position;

            for (int i = 0; i < starCount; i++)
            {
                GameObject star = new GameObject($"VoidStar_{i}");
                star.transform.SetParent(transform, false);
                star.transform.localPosition = new Vector3(
                    Random.Range(-fieldSize.x * 0.5f, fieldSize.x * 0.5f),
                    Random.Range(-fieldSize.y * 0.5f, fieldSize.y * 0.5f),
                    5f
                );

                float scale = Random.Range(0.2f, 0.55f);
                star.transform.localScale = Vector3.one * scale;

                SpriteRenderer sr = star.AddComponent<SpriteRenderer>();
                sr.sprite = starSprite;
                sr.sortingOrder = -1200;
                float brightness = Random.Range(0.35f, 0.95f);
                sr.color = new Color(brightness * 0.85f, brightness * 0.9f, brightness, Random.Range(0.4f, 0.9f));
            }
        }

        private void LateUpdate()
        {
            if (_camTransform == null) return;
            transform.position = _initialOffset + new Vector3(
                _camTransform.position.x * parallaxFollow,
                _camTransform.position.y * parallaxFollow,
                0f
            );
        }
    }
}
