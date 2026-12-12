using UnityEngine;

namespace CosmicMythos
{
    public enum CosmicUnlockId
    {
        FirstBossSlain,
        Floor2Mastery,
        GodTransformation,
        Slayer50Foes,
        CosmosAscendant,
        BossRushConqueror
    }

    /// <summary>
    /// Isaac-style persistent run Achievement / Secret milestones stored in PlayerPrefs.
    /// Completing milestones announces an unlock toast and grants small permanent starting bonuses.
    /// </summary>
    public static class CosmicUnlockTracker
    {
        private const string PREFIX = "Cosmos_Unlock_";
        private const string KILLS_KEY = "Cosmos_LifetimeKills";
        private const string STREAK_KEY = "Cosmos_WinStreak";
        private const string BEST_STREAK_KEY = "Cosmos_BestWinStreak";

        public static int GetCurrentWinStreak() => PlayerPrefs.GetInt(STREAK_KEY, 0);
        public static int GetBestWinStreak() => PlayerPrefs.GetInt(BEST_STREAK_KEY, 0);

        public static void RecordRunOutcome(bool victory)
        {
            int next = victory ? GetCurrentWinStreak() + 1 : 0;
            PlayerPrefs.SetInt(STREAK_KEY, next);
            if (next > GetBestWinStreak())
            {
                PlayerPrefs.SetInt(BEST_STREAK_KEY, next);
            }
            PlayerPrefs.Save();
        }

        public static bool IsUnlocked(CosmicUnlockId id) => PlayerPrefs.GetInt(PREFIX + id, 0) == 1;

        public static int GetUnlockedCount()
        {
            int count = 0;
            foreach (CosmicUnlockId id in System.Enum.GetValues(typeof(CosmicUnlockId)))
            {
                if (IsUnlocked(id)) count++;
            }
            return count;
        }

        public static int GetTotalMilestoneCount() => System.Enum.GetValues(typeof(CosmicUnlockId)).Length;

        public static string GetDetailedSecretsText()
        {
            var sb = new System.Text.StringBuilder();
            foreach (CosmicUnlockId id in System.Enum.GetValues(typeof(CosmicUnlockId)))
            {
                bool done = IsUnlocked(id);
                string tag = done ? "<color=#7CFF9B>[UNLOCKED]</color>" : "<color=#8E9AAF>[LOCKED]</color>";
                string req = done ? GetRewardDescription(id) : GetRequirementHint(id);
                sb.AppendLine($"{tag} <b>{GetTitle(id)}</b> — {req}");
            }
            return sb.ToString().TrimEnd();
        }

        private static string GetRequirementHint(CosmicUnlockId id)
        {
            switch (id)
            {
                case CosmicUnlockId.FirstBossSlain: return "Defeat any Floor Guardian Boss.";
                case CosmicUnlockId.Floor2Mastery: return "Clear Floor 2 & enter Floor 3.";
                case CosmicUnlockId.GodTransformation: return "Reach 3 Devotion in any God Aspect.";
                case CosmicUnlockId.Slayer50Foes: return "Slay 50 enemies across runs.";
                case CosmicUnlockId.CosmosAscendant: return "Complete Floor 10.";
                case CosmicUnlockId.BossRushConqueror: return "Conquer the Boss Rush Gauntlet (Floor 2+).";
                default: return string.Empty;
            }
        }

        public static void TryUnlock(CosmicUnlockId id)
        {
            if (IsUnlocked(id)) return;

            PlayerPrefs.SetInt(PREFIX + id, 1);
            PlayerPrefs.Save();

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicModalUIController.Instance?.ShowPickupBanner(
                $"SECRET UNLOCKED: {GetTitle(id)}",
                GetRewardDescription(id)
            );
        }

        public static void RecordEnemyKill()
        {
            int total = PlayerPrefs.GetInt(KILLS_KEY, 0) + 1;
            PlayerPrefs.SetInt(KILLS_KEY, total);
            if (total >= 50)
            {
                TryUnlock(CosmicUnlockId.Slayer50Foes);
            }
        }

        public static int GetBonusStartingDust() => IsUnlocked(CosmicUnlockId.FirstBossSlain) ? 5 : 0;
        public static float GetBonusStartingSoulFire() => IsUnlocked(CosmicUnlockId.Floor2Mastery) ? 10f : 0f;
        public static float GetBonusBasePower() => IsUnlocked(CosmicUnlockId.GodTransformation) ? 2f : 0f;
        public static int GetBonusStartingSparks() => IsUnlocked(CosmicUnlockId.Slayer50Foes) ? 1 : 0;
        public static float GetBonusMaxHealth() => IsUnlocked(CosmicUnlockId.CosmosAscendant) ? 15f : 0f;
        public static float GetBonusBaseFortune() => IsUnlocked(CosmicUnlockId.BossRushConqueror) ? 1f : 0f;

        private static string GetTitle(CosmicUnlockId id)
        {
            switch (id)
            {
                case CosmicUnlockId.FirstBossSlain: return "First Starlight";
                case CosmicUnlockId.Floor2Mastery: return "Twin Aspects";
                case CosmicUnlockId.GodTransformation: return "Vessel of the Five";
                case CosmicUnlockId.Slayer50Foes: return "32-Cut Executioner";
                case CosmicUnlockId.CosmosAscendant: return "Heart of Tilde";
                case CosmicUnlockId.BossRushConqueror: return "100th Billion Trial";
                default: return id.ToString();
            }
        }

        private static string GetRewardDescription(CosmicUnlockId id)
        {
            switch (id)
            {
                case CosmicUnlockId.FirstBossSlain: return "Permanent +5 Starting Cosmic Dust!";
                case CosmicUnlockId.Floor2Mastery: return "Permanent +10 Starting Soul Fire!";
                case CosmicUnlockId.GodTransformation: return "Permanent +2 Base Power!";
                case CosmicUnlockId.Slayer50Foes: return "Permanent +1 Starting Shatter Spark!";
                case CosmicUnlockId.CosmosAscendant: return "Permanent +15 Starting Max Life!";
                case CosmicUnlockId.BossRushConqueror: return "Permanent +1 Starting Fortune (Luck)!";
                default: return string.Empty;
            }
        }
    }
}
