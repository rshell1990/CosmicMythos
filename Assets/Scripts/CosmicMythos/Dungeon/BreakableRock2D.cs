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

        [Header("Isaac-Style Tinted Rock")]
        public bool isTintedRock = false;
        public GameObject guaranteedSoulFirePrefab;
        public GameObject guaranteedKeyPrefab;

        private bool _shattered;

        private void Awake()
        {
            gameObject.tag = "Environment";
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
                    Instantiate(guaranteedSoulFirePrefab, transform.position + Vector3.left * 0.25f, Quaternion.identity);
                }
                if (guaranteedKeyPrefab != null)
                {
                    Instantiate(guaranteedKeyPrefab, transform.position + Vector3.right * 0.25f, Quaternion.identity);
                }
            }
            else if (optionalLootDropPrefab != null && Random.value <= lootDropChance)
            {
                Instantiate(optionalLootDropPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
