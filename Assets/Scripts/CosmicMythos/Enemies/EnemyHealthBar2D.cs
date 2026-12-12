using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Procedural overhead 2D health bar for standard enemies & minibosses.
    /// Appears automatically once an enemy takes damage, or always when the player holds Eye of Fate (Spider Mod).
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class EnemyHealthBar2D : MonoBehaviour
    {
        public float barWidth = 0.85f;
        public float barHeight = 0.09f;
        public float yOffset = 0.65f;

        private static Sprite _whitePixelSprite;
        private CosmicHealth _health;
        private GameObject _barRoot;
        private Transform _fillTransform;

        private static Sprite GetWhiteSprite()
        {
            if (_whitePixelSprite == null)
            {
                Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                _whitePixelSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            }
            return _whitePixelSprite;
        }

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            BuildBarVisual();
        }

        private void OnEnable()
        {
            if (_health != null) _health.onHealthChanged.AddListener(HandleHealthChanged);
        }

        private void OnDisable()
        {
            if (_health != null) _health.onHealthChanged.RemoveListener(HandleHealthChanged);
        }

        private void Start()
        {
            RefreshBar();
        }

        private void Update()
        {
            if (_barRoot == null || _health == null) return;

            bool damaged = _health.currentHealth < _health.maxHealth - 0.01f;
            bool shouldShow = !_health.IsDead && (damaged || SiblingInventory.ShowAllEnemyHealthBars);
            if (_barRoot.activeSelf != shouldShow)
            {
                _barRoot.SetActive(shouldShow);
            }
        }

        private void BuildBarVisual()
        {
            Sprite px = GetWhiteSprite();

            _barRoot = new GameObject("EnemyHPBar");
            _barRoot.transform.SetParent(transform, false);
            _barRoot.transform.localPosition = new Vector3(0f, yOffset, 0f);

            GameObject bg = new GameObject("BG");
            bg.transform.SetParent(_barRoot.transform, false);
            bg.transform.localScale = new Vector3(barWidth + 0.05f, barHeight + 0.04f, 1f);
            SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sprite = px;
            bgSr.color = new Color(0.06f, 0.06f, 0.1f, 0.85f);
            bgSr.sortingOrder = 1600;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(_barRoot.transform, false);
            fill.transform.localScale = new Vector3(barWidth, barHeight, 1f);
            SpriteRenderer fillSr = fill.AddComponent<SpriteRenderer>();
            fillSr.sprite = px;
            fillSr.color = new Color(0.95f, 0.28f, 0.36f, 1f);
            fillSr.sortingOrder = 1605;
            _fillTransform = fill.transform;

            _barRoot.SetActive(false);
        }

        private void HandleHealthChanged(float current, float max) => RefreshBar();

        private void RefreshBar()
        {
            if (_health == null || _fillTransform == null) return;
            float ratio = _health.maxHealth > 0f ? Mathf.Clamp01(_health.currentHealth / _health.maxHealth) : 0f;
            _fillTransform.localScale = new Vector3(barWidth * ratio, barHeight, 1f);
            _fillTransform.localPosition = new Vector3(-barWidth * (1f - ratio) * 0.5f, 0f, 0f);
        }
    }
}
