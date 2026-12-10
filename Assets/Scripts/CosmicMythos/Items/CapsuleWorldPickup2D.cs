using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// World pickup for Isaac-style Unidentified Astral Capsules (Pills).
    /// Tints itself to one of the 6 run colors and slots into the player's [Tab] EchoHolder slot.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CapsuleWorldPickup2D : MonoBehaviour
    {
        public int colorIndex = -1;
        public GameObject selfPrefabReference;
        private float _cooldownTimer;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            if (colorIndex < 0 || colorIndex >= AstralCapsuleSystem.CapsuleColorCount)
            {
                colorIndex = Random.Range(0, AstralCapsuleSystem.CapsuleColorCount);
            }
        }

        private void Start()
        {
            ApplySwatch();
        }

        public void SetColorIndex(int idx)
        {
            colorIndex = Mathf.Clamp(idx, 0, AstralCapsuleSystem.CapsuleColorCount - 1);
            ApplySwatch();
        }

        public void StartCooldown(float seconds)
        {
            _cooldownTimer = seconds;
        }

        private void ApplySwatch()
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = AstralCapsuleSystem.GetOrEnsureInstance().GetColorSwatch(colorIndex);
            }
        }

        private void Update()
        {
            if (_cooldownTimer > 0f) _cooldownTimer -= Time.deltaTime;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_cooldownTimer > 0f || !other.CompareTag("Player")) return;

            if (other.TryGetComponent(out EchoHolder holder) && holder.PickupCapsule(colorIndex, selfPrefabReference))
            {
                CosmicAudioManager.Instance?.PlayPickup();
                Destroy(gameObject);
            }
        }
    }
}
