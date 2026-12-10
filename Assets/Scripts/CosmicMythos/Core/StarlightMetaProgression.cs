using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Persistent PlayerPrefs-backed Starlight upgrades spent at the Pillar Hub between runs.
    /// </summary>
    public static class StarlightMetaProgression
    {
        private const string HpRankKey = "Cosmos_Meta_HpRank";
        private const string SoulFireRankKey = "Cosmos_Meta_SoulFireRank";
        private const string PowerRankKey = "Cosmos_Meta_PowerRank";
        private const string PouchRankKey = "Cosmos_Meta_PouchRank";

        public const int MaxRankPerUpgrade = 5;

        public enum MetaUpgradeType { MothersHeartHP, FirstTearSoulFire, CutPower, AstralPouch }

        public static int GetRank(MetaUpgradeType type)
        {
            return PlayerPrefs.GetInt(GetKey(type), 0);
        }

        public static int GetUpgradeCost(MetaUpgradeType type)
        {
            int rank = GetRank(type);
            return 10 + (rank * 10);
        }

        public static bool TryPurchaseUpgrade(MetaUpgradeType type, CosmicRunManager runManager)
        {
            if (runManager == null) return false;
            int rank = GetRank(type);
            if (rank >= MaxRankPerUpgrade) return false;

            int cost = GetUpgradeCost(type);
            if (!runManager.TrySpendSavedStarlight(cost)) return false;

            PlayerPrefs.SetInt(GetKey(type), rank + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static float GetBonusMaxHealth() => GetRank(MetaUpgradeType.MothersHeartHP) * 15f;
        public static float GetBonusStartingSoulFire() => GetRank(MetaUpgradeType.FirstTearSoulFire) * 10f;
        public static float GetBonusBasePower() => GetRank(MetaUpgradeType.CutPower) * 3f;
        public static int GetBonusStartingDust() => GetRank(MetaUpgradeType.AstralPouch) * 8;
        public static int GetBonusStartingSparks() => GetRank(MetaUpgradeType.AstralPouch) / 2;

        private static string GetKey(MetaUpgradeType type)
        {
            switch (type)
            {
                case MetaUpgradeType.MothersHeartHP: return HpRankKey;
                case MetaUpgradeType.FirstTearSoulFire: return SoulFireRankKey;
                case MetaUpgradeType.CutPower: return PowerRankKey;
                case MetaUpgradeType.AstralPouch: return PouchRankKey;
                default: return HpRankKey;
            }
        }
    }
}
