using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Spawns floating damage numbers in world space whenever entities take damage.
    /// Can be used with a custom prefab or builds lightweight TMP text on the fly.
    /// </summary>
    public class DamageNumberSpawner : MonoBehaviour
    {
        public static DamageNumberSpawner Instance { get; private set; }

        [Header("Optional Prefab (Auto-Creates TMP if Null)")]
        public FloatingDamageNumber damageNumberPrefab;
        public TMP_FontAsset pixelFont;
        public float fontSize = 5.5f;
        public Color normalDamageColor = new Color(1f, 0.85f, 0.25f, 1f);
        public Color heavyDamageColor = new Color(1f, 0.45f, 0.15f, 1f);
        public Color playerDamageColor = new Color(1f, 0.25f, 0.3f, 1f);
        public float heavyThreshold = 150f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SpawnDamage(Vector3 worldPos, float amount, bool isPlayerTarget = false)
        {
            Vector3 spawnPos = worldPos + new Vector3(Random.Range(-0.25f, 0.25f), 0.55f, 0f);
            Color color = isPlayerTarget
                ? playerDamageColor
                : (amount >= heavyThreshold ? heavyDamageColor : normalDamageColor);

            FloatingDamageNumber instance;
            if (damageNumberPrefab != null)
            {
                instance = Instantiate(damageNumberPrefab, spawnPos, Quaternion.identity);
            }
            else
            {
                GameObject go = new GameObject("DmgNumber");
                go.transform.position = spawnPos;
                TextMeshPro tmp = go.AddComponent<TextMeshPro>();
                tmp.fontSize = fontSize;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.sortingOrder = 2500;
                tmp.fontStyle = FontStyles.Bold;
                if (pixelFont != null) tmp.font = pixelFont;

                instance = go.AddComponent<FloatingDamageNumber>();
                instance.textMesh = tmp;
            }

            instance.Initialize(amount, color);
        }
    }
}
