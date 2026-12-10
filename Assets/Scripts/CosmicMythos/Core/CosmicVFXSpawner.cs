using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Lightweight pixel-art VFX particle burst spawner for tear splashes,
    /// golden enemy shatter bursts, and Shatter Spark explosions.
    /// </summary>
    public class CosmicVFXSpawner : MonoBehaviour
    {
        public static CosmicVFXSpawner Instance { get; private set; }

        public Sprite pixelSparkSprite;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SpawnTearSplash(Vector3 pos, Color color) => SpawnBurst(pos, color, 5, 2.8f, 0.25f, 0.22f);
        public void SpawnHitSparks(Vector3 pos, Color color) => SpawnBurst(pos, color, 7, 3.6f, 0.3f, 0.26f);
        public void SpawnEnemyDeathBurst(Vector3 pos) => SpawnBurst(pos, new Color(1f, 0.85f, 0.25f, 1f), 14, 5.2f, 0.48f, 0.34f);
        public void SpawnExplosionBurst(Vector3 pos) => SpawnBurst(pos, new Color(1f, 0.5f, 0.15f, 1f), 20, 7.2f, 0.52f, 0.44f);

        public void SpawnBurst(Vector3 pos, Color color, int count, float speed, float lifetime, float baseScale)
        {
            if (pixelSparkSprite == null) return;

            for (int i = 0; i < count; i++)
            {
                GameObject spark = new GameObject("VFX_Spark");
                spark.transform.position = pos;
                spark.transform.localScale = Vector3.one * Random.Range(baseScale * 0.65f, baseScale * 1.2f);

                SpriteRenderer sr = spark.AddComponent<SpriteRenderer>();
                sr.sprite = pixelSparkSprite;
                sr.color = color;
                sr.sortingOrder = 1600;

                float angle = Random.Range(0f, Mathf.PI * 2f);
                Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(speed * 0.45f, speed);

                SparkParticle2D p = spark.AddComponent<SparkParticle2D>();
                p.Initialize(vel, lifetime, color);
            }
        }
    }
}
