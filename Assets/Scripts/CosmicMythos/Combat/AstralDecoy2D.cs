using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Dreams Sibling decoy spawned on dash: draws nearby enemy aggro and detonates into astral AoE on expiration.
    /// </summary>
    public class AstralDecoy2D : MonoBehaviour
    {
        public static Transform ActiveDecoy { get; private set; }

        public float lifetime = 3.2f;
        public float burstRadius = 3.2f;
        public float burstDamage = 28f;

        private float _timer;

        private void OnEnable()
        {
            ActiveDecoy = transform;
        }

        private void OnDisable()
        {
            if (ActiveDecoy == transform) ActiveDecoy = null;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0.85f, 0.2f, _timer / lifetime);
            if (TryGetComponent(out SpriteRenderer sr))
            {
                Color c = sr.color;
                c.a = alpha;
                sr.color = c;
            }

            if (_timer >= lifetime)
            {
                DetonateAndDestroy();
            }
        }

        private void DetonateAndDestroy()
        {
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.82f, 0.55f, 1f, 1f), 10, 4.5f, 0.35f, 0.3f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, burstRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].CompareTag("Enemy") && hits[i].TryGetComponent(out CosmicHealth hp))
                {
                    hp.TakeDamage(burstDamage);
                }
            }
            Destroy(gameObject);
        }
    }
}
