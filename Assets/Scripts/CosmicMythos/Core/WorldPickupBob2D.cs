using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Subtle vertical floating bob for world pickups, chests, pedestals, and portals.
    /// </summary>
    public class WorldPickupBob2D : MonoBehaviour
    {
        public float bobAmplitude = 0.08f;
        public float bobSpeed = 3.0f;

        private Vector3 _baseLocalPos;
        private float _phase;

        private void Start()
        {
            _baseLocalPos = transform.localPosition;
            _phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            Vector3 p = _baseLocalPos;
            p.y += Mathf.Sin((Time.time * bobSpeed) + _phase) * bobAmplitude;
            transform.localPosition = p;
        }
    }
}
