using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Top-center Boss Health Bar (e.g., "SOLARIS, THE BLINDING GRIEF").
    /// Automatically shows when a Boss binds to it and hides on Boss defeat.
    /// </summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        public static BossHealthBarUI Instance { get; private set; }

        [Header("UI Elements")]
        public GameObject barRoot;
        public TextMeshProUGUI bossTitleText;
        public Slider healthSlider;

        private CosmicHealth _boundBoss;

        private void Awake()
        {
            Instance = this;
            if (barRoot != null) barRoot.SetActive(false);
        }

        public void BindBoss(string bossTitle, CosmicHealth bossHealth)
        {
            UnbindCurrent();
            if (bossHealth == null) return;

            _boundBoss = bossHealth;
            _boundBoss.onHealthChanged.AddListener(HandleBossHealthChanged);
            _boundBoss.onDeath.AddListener(HandleBossDeath);

            if (bossTitleText != null) bossTitleText.text = bossTitle.ToUpperInvariant();
            if (barRoot != null) barRoot.SetActive(true);

            CosmicAudioManager.Instance?.PlayBossRoar();
            CosmicAudioManager.Instance?.SetBossMusicActive(true);
            CosmicModalUIController.Instance?.ShowPickupBanner(
                $"GUARDIAN: {bossTitle.ToUpperInvariant()}",
                "Defeat the Floor Guardian to open the Ascension Portal!"
            );

            HandleBossHealthChanged(_boundBoss.currentHealth, _boundBoss.maxHealth);
        }

        private void HandleBossHealthChanged(float current, float max)
        {
            if (healthSlider != null)
            {
                healthSlider.maxValue = max;
                healthSlider.value = current;
            }
        }

        private void HandleBossDeath()
        {
            UnbindCurrent();
            CosmicAudioManager.Instance?.SetBossMusicActive(false);
            if (barRoot != null) barRoot.SetActive(false);
        }

        public void ForceHide()
        {
            UnbindCurrent();
            CosmicAudioManager.Instance?.SetBossMusicActive(false);
            if (barRoot != null) barRoot.SetActive(false);
        }

        private void UnbindCurrent()
        {
            if (_boundBoss == null) return;
            _boundBoss.onHealthChanged.RemoveListener(HandleBossHealthChanged);
            _boundBoss.onDeath.RemoveListener(HandleBossDeath);
            _boundBoss = null;
        }
    }
}
