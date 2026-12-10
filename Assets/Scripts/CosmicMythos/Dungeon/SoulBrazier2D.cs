using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac Confessional-style Soul Brazier:
    /// Sacrifices excess Base Life (bypassing Soul Fire) via [F] to forge Soul Fire
    /// and roll a chance to cleanse the current floor's active FloorCurseManager curse.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SoulBrazier2D : MonoBehaviour
    {
        [Header("Purification Settings")]
        public float lifeCost = 20f;
        public float soulFireReward = 20f;
        [Range(0f, 1f)] public float curseCleanseChance = 0.4f;
        public int maxUses = 3;
        public KeyCode interactKey = KeyCode.F;

        private int _usesLeft;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _usesLeft = maxUses;
        }

        private void Update()
        {
            if (_playerInRange && _usesLeft > 0 && Input.GetKeyDown(interactKey))
            {
                PurifyLife();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;
            RefreshPrompt();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        private void RefreshPrompt()
        {
            if (_usesLeft <= 0)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
                return;
            }
            InteractionPromptHUD.Instance?.ShowPrompt(
                this,
                $"[{interactKey}] Soul Brazier (-{lifeCost:F0} Life -> +{soulFireReward:F0} Soul Fire & Cleanse)"
            );
        }

        public void PurifyLife()
        {
            if (_usesLeft <= 0 || _playerObj == null) return;

            CosmicHealth health = _playerObj.GetComponent<CosmicHealth>();
            if (health == null) return;

            if (health.currentHealth <= lifeCost)
            {
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Insufficient Life",
                    "You cannot kindle Soul Fire with your final spark of Life."
                );
                return;
            }

            health.TakeDamage(lifeCost, ignoreIFrames: true, bypassSoulFire: true);
            health.IncreaseMaxSoulFire(5f, false);
            health.AddSoulFire(soulFireReward);
            _usesLeft--;

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.45f, 0.92f, 1f), 14, 4.8f, 0.4f, 0.28f);

            if (FloorCurseManager.Instance != null
                && FloorCurseManager.Instance.activeCurse != FloorCurseType.None
                && (_usesLeft == 0 || Random.value <= curseCleanseChance))
            {
                FloorCurseManager.Instance.ClearAllCurseEffects();
                CosmicModalUIController.Instance?.ShowPickupBanner(
                    "Curse Purified",
                    "The Soul Brazier banishes the floor's eclipse and fog!"
                );
            }

            if (_usesLeft <= 0)
            {
                InteractionPromptHUD.Instance?.HidePrompt(this);
                Destroy(gameObject, 0.15f);
                return;
            }

            RefreshPrompt();
        }
    }
}
