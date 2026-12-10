using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Cracked 2D wall guarding Secret Rooms. Shatters on bomb blast and activates the hidden bridge.
    /// </summary>
    public class SecretWallBarrier2D : MonoBehaviour
    {
        public GameObject hiddenLightBridge;
        public GameObject shatterDebrisVFX;
        public RoomType secretRoomLinkType = RoomType.Secret;
        [HideInInspector] public Vector2Int linkedSecretGridPos;

        private bool _isRevealed;
        private SpriteRenderer _sr;
        private Color _baseColor = Color.white;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
        }

        private void Start()
        {
            if (hiddenLightBridge != null && !_isRevealed)
            {
                hiddenLightBridge.SetActive(false);
            }
        }

        private void Update()
        {
            if (_isRevealed || _sr == null) return;
            float shimmer = 0.85f + Mathf.Sin(Time.time * 3.2f) * 0.15f;
            _sr.color = new Color(_baseColor.r * shimmer, _baseColor.g * shimmer, Mathf.Min(1f, _baseColor.b * 1.15f), _baseColor.a);
        }

        public void RevealSecretPassage()
        {
            if (_isRevealed) return;
            _isRevealed = true;

            if (shatterDebrisVFX != null)
            {
                Instantiate(shatterDebrisVFX, transform.position, Quaternion.identity);
            }

            if (hiddenLightBridge != null)
            {
                hiddenLightBridge.SetActive(true);
            }

            CosmicFloorGenerator2D floorGen = FindFirstObjectByType<CosmicFloorGenerator2D>();
            if (floorGen != null)
            {
                floorGen.RevealRoom(linkedSecretGridPos);
            }

            Destroy(gameObject);
        }
    }
}
