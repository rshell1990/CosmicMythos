using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Interior Isaac-style rock/crater obstacle blocking movement & tears,
    /// destructible by Shatter Sparks (bombs) with optional loot drops.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BreakableRock2D : MonoBehaviour
    {
        public GameObject shatterVFXPrefab;
        public GameObject optionalLootDropPrefab;
        [Range(0f, 1f)] public float lootDropChance = 0.25f;

        [Header("Isaac-Style Tinted Rock & Crawlspace")]
        public bool isTintedRock = false;
        public GameObject guaranteedSoulFirePrefab;
        public GameObject guaranteedKeyPrefab;
        public GameObject crawlspacePrefab;
        [Range(0f, 1f)] public float crawlspaceChance = 0.1f;

        private bool _shattered;
        private SpriteRenderer _sr;
        private Color _baseColor = Color.white;

        private void Awake()
        {
            gameObject.tag = "Environment";
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
        }

        private void Update()
        {
            if (!isTintedRock || _shattered || _sr == null) return;
            float glint = 0.85f + Mathf.Sin(Time.time * 4.0f) * 0.15f;
            _sr.color = new Color(_baseColor.r * glint, _baseColor.g * glint, Mathf.Min(1f, _baseColor.b * 1.15f), _baseColor.a);
        }

        public void Shatter()
        {
            if (_shattered) return;
            _shattered = true;

            if (shatterVFXPrefab != null)
            {
                Instantiate(shatterVFXPrefab, transform.position, Quaternion.identity);
            }

            if (isTintedRock)
            {
                if (guaranteedSoulFirePrefab != null)
                {
                    Instantiate(guaranteedSoulFirePrefab, transform.position + Vector3.left * 0.25f, Quaternion.identity, transform.parent);
                }
                if (guaranteedKeyPrefab != null)
                {
                    Instantiate(guaranteedKeyPrefab, transform.position + Vector3.right * 0.25f, Quaternion.identity, transform.parent);
                }
            }
            else
            {
                if (crawlspacePrefab != null && AstralCrawlspace2D.CrawlspacesThisFloor == 0)
                {
                    float fortuneBonus = 0f;
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null && player.TryGetComponent(out SiblingStats stats) && stats.Fortune > 0f)
                    {
                        fortuneBonus = stats.Fortune * 0.02f;
                    }
                    if (Random.value <= crawlspaceChance + fortuneBonus)
                    {
                        AstralCrawlspace2D.CrawlspacesThisFloor++;
                        Instantiate(crawlspacePrefab, transform.position, Quaternion.identity, transform.parent);
                        Destroy(gameObject);
                        return;
                    }
                }

                if (optionalLootDropPrefab != null && Random.value <= lootDropChance)
                {
                    Instantiate(optionalLootDropPrefab, transform.position, Quaternion.identity, transform.parent);
                }
            }

            Destroy(gameObject);
        }
    }
}
