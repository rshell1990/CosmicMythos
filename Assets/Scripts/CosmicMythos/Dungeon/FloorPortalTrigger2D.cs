using UnityEngine;

namespace CosmicMythos
{
    [RequireComponent(typeof(Collider2D))]
    public class FloorPortalTrigger2D : MonoBehaviour
    {
        public KeyCode enterKey = KeyCode.F;
        private bool _playerInRange;

        private void Update()
        {
            if (_playerInRange && Input.GetKeyDown(enterKey))
            {
                if (CosmicRunManager.Instance != null)
                {
                    CosmicRunManager.Instance.CompleteCurrentFloor();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{enterKey}] Enter Ascension Portal");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = false;
                InteractionPromptHUD.Instance?.HidePrompt(this);
            }
        }
    }
}
