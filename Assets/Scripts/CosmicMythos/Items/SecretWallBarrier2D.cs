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

        private void Start()
        {
            if (hiddenLightBridge != null && !_isRevealed)
            {
                hiddenLightBridge.SetActive(false);
            }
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
