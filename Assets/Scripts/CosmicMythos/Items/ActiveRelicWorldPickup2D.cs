using UnityEngine;

namespace CosmicMythos
{
    [RequireComponent(typeof(Collider2D))]
    public class ActiveRelicWorldPickup2D : MonoBehaviour
    {
        public ActiveRelicData relicData;
        [HideInInspector] public float savedCharge = -1f;
        private float _cooldown;

        private void Update()
        {
            if (_cooldown > 0f) _cooldown -= Time.deltaTime;
        }

        public void StartCooldown(float duration) => _cooldown = duration;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_cooldown > 0f || relicData == null) return;

            if (other.CompareTag("Player") && other.TryGetComponent(out ActiveRelicHolder holder))
            {
                holder.EquipActiveRelic(relicData, transform.position);
                if (savedCharge >= 0f) holder.currentCharge = savedCharge;
                Destroy(gameObject);
            }
        }
    }
}
