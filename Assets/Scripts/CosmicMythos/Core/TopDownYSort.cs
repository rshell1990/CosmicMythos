using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Sorts 2D SpriteRenderers along the Y axis for crisp top-down 2.5D depth overlap.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class TopDownYSort : MonoBehaviour
    {
        public int sortingOffset = 1000;
        public int precision = 10;
        public bool isStaticProp = false;

        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            UpdateOrder();
        }

        private void LateUpdate()
        {
            if (!isStaticProp)
            {
                UpdateOrder();
            }
        }

        public void UpdateOrder()
        {
            if (_sr == null) return;
            _sr.sortingOrder = sortingOffset - Mathf.RoundToInt(transform.position.y * precision);
        }
    }
}
