using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Bottom-center prompt showing contextual "[F] ..." actions when the player approaches interactables.
    /// </summary>
    public class InteractionPromptHUD : MonoBehaviour
    {
        public static InteractionPromptHUD Instance { get; private set; }

        public GameObject promptRoot;
        public TextMeshProUGUI promptText;

        private Object _currentOwner;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (promptRoot != null) promptRoot.SetActive(false);
        }

        public void ShowPrompt(Object owner, string message)
        {
            _currentOwner = owner;
            if (promptText != null) promptText.text = message;
            if (promptRoot != null) promptRoot.SetActive(true);
        }

        public void HidePrompt(Object owner)
        {
            if (_currentOwner != owner) return;
            _currentOwner = null;
            if (promptRoot != null) promptRoot.SetActive(false);
        }
    }
}
