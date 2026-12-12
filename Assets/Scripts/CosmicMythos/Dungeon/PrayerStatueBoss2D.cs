using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style awakenable Angel Statue inside Prayer Sanctuaries:
    /// Bombing this silent statue with a Shatter Spark [G] awakens a Fallen Seraph Boss
    /// whose defeat rewards Astral Keys, Soul Fire, and a Relic Pedestal.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PrayerStatueBoss2D : MonoBehaviour
    {
        [Header("Fallen Seraph Encounter")]
        public string guardianTitle = "FALLEN SERAPH OF GRIEF";
        public GameObject seraphEnemyPrefab;
        public float guardianMaxHealth = 240f;

        [Header("Victory Rewards")]
        public GameObject relicPedestalPrefab;
        public GameObject astralKeyPrefab;
        public GameObject soulFirePrefab;
        public int bonusKeysOnVictory = 2;

        private bool _awakened;
        private Vector3 _rewardPos;
        private Transform _roomParent;

        public void AwakenFromBomb()
        {
            if (_awakened) return;
            _awakened = true;

            _rewardPos = transform.position;
            _roomParent = transform.parent;

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.88f, 0.95f, 1f), 22, 6.5f, 0.45f, 0.34f);
            CosmicCamera2D.Instance?.Shake(0.35f, 0.25f);

            if (seraphEnemyPrefab == null)
            {
                DropVictoryRewards();
                Destroy(gameObject);
                return;
            }

            GameObject bossObj = Instantiate(seraphEnemyPrefab, transform.position, Quaternion.identity, _roomParent);
            bossObj.name = "FallenSeraphGuardian";
            bossObj.transform.localScale = Vector3.one * 1.45f;

            if (bossObj.TryGetComponent(out CosmicHealth health))
            {
                float loopScale = CosmicRunManager.Instance != null ? CosmicRunManager.Instance.EnemyHealthLoopMultiplier : 1f;
                health.maxHealth = guardianMaxHealth * loopScale;
                health.currentHealth = health.maxHealth;
                health.SetBaseTint(new Color(0.85f, 0.95f, 1f));
                health.onDeath.AddListener(DropVictoryRewards);
                BossHealthBarUI.Instance?.BindBoss(guardianTitle, health);
            }

            CosmicModalUIController.Instance?.ShowPickupBanner(guardianTitle, "The Sanctuary Statue shatters — survive its judgment!");
            Destroy(gameObject);
        }

        private void DropVictoryRewards()
        {
            CosmicAudioManager.Instance?.PlayVictory();

            if (relicPedestalPrefab != null)
            {
                Object.Instantiate(relicPedestalPrefab, _rewardPos, Quaternion.identity, _roomParent);
            }

            if (soulFirePrefab != null)
            {
                Object.Instantiate(soulFirePrefab, _rewardPos + Vector3.up * 0.9f, Quaternion.identity, _roomParent);
            }

            if (astralKeyPrefab != null)
            {
                for (int i = 0; i < bonusKeysOnVictory; i++)
                {
                    float xDir = i % 2 == 0 ? -0.95f : 0.95f;
                    Object.Instantiate(astralKeyPrefab, _rewardPos + new Vector3(xDir, -0.45f, 0f), Quaternion.identity, _roomParent);
                }
            }

            CosmicModalUIController.Instance?.ShowPickupBanner("SERAPH PACIFIED", "Earned +2 Astral Keys, Soul Fire & a Relic!");
        }
    }
}
