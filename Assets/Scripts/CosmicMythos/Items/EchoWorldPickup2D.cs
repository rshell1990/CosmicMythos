using UnityEngine;

namespace CosmicMythos
{
    [RequireComponent(typeof(Collider2D))]
    public class EchoWorldPickup2D : MonoBehaviour
    {
        public EchoConsumableData echoData;
        public GameObject selfPrefabReference;
        private float _cooldown;

        private void Update()
        {
            if (_cooldown > 0f) _cooldown -= Time.deltaTime;
        }

        public void StartCooldown(float duration) => _cooldown = duration;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_cooldown > 0f || echoData == null) return;

            if (other.CompareTag("Player") && other.TryGetComponent(out EchoHolder holder))
            {
                if (holder.PickupEcho(echoData, selfPrefabReference))
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
