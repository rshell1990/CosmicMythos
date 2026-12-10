using UnityEngine;

namespace CosmicMythos
{
    [RequireComponent(typeof(Collider2D))]
    public class PixiePickup2D : MonoBehaviour
    {
        public PixieData pixieData;
        private float _cooldownTimer;

        private void Update()
        {
            if (_cooldownTimer > 0f) _cooldownTimer -= Time.deltaTime;
        }

        public void StartPickupCooldown(float duration) => _cooldownTimer = duration;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_cooldownTimer > 0f || pixieData == null) return;

            if (other.CompareTag("Player") && other.TryGetComponent(out PixieHolder holder))
            {
                holder.EquipPixie(pixieData, transform.position);
                Destroy(gameObject);
            }
        }
    }
}
