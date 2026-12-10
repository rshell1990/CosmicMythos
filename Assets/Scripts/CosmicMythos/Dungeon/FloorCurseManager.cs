using UnityEngine;

namespace CosmicMythos
{
    public enum FloorCurseType
    {
        None,
        CurseOfTheEclipse,   // Solar Darkness hazard active across the floor (Star Nodes protect you)
        CurseOfTheUncharted, // Isaac Curse of the Lost: hides unvisited rooms & special labels on Minimap
        CurseOfTheBlind      // Isaac Curse of the Blind: masks Relic/Shop identities until claimed
    }

    /// <summary>
    /// Rolls and applies optional Isaac-style Floor Curses on Floor 2+.
    /// </summary>
    public class FloorCurseManager : MonoBehaviour
    {
        public static FloorCurseManager Instance { get; private set; }
        public static bool IsBlindCurseActive => Instance != null && Instance.activeCurse == FloorCurseType.CurseOfTheBlind;

        [Range(0f, 1f)] public float curseChanceFloor2Plus = 0.35f;
        public FloorCurseType activeCurse = FloorCurseType.None;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public FloorCurseType RollCurseForFloor(int floorNumber)
        {
            ClearAllCurseEffects();

            if (floorNumber <= 1 || Random.value > curseChanceFloor2Plus)
            {
                activeCurse = FloorCurseType.None;
                return activeCurse;
            }

            int roll = Random.Range(0, 3);
            activeCurse = roll == 0
                ? FloorCurseType.CurseOfTheEclipse
                : (roll == 1 ? FloorCurseType.CurseOfTheUncharted : FloorCurseType.CurseOfTheBlind);

            ApplyActiveCurse();
            return activeCurse;
        }

        public string GetCurseBannerLabel()
        {
            switch (activeCurse)
            {
                case FloorCurseType.CurseOfTheEclipse: return "CURSE OF THE ECLIPSE — Stay near Starlight!";
                case FloorCurseType.CurseOfTheUncharted: return "CURSE OF THE UNCHARTED — Map Fogged!";
                case FloorCurseType.CurseOfTheBlind: return "CURSE OF THE BLIND — Items Veiled!";
                default: return string.Empty;
            }
        }

        private void ApplyActiveCurse()
        {
            if (activeCurse == FloorCurseType.CurseOfTheEclipse)
            {
                SolarDarknessManager2D darkness = FindFirstObjectByType<SolarDarknessManager2D>();
                if (darkness != null) darkness.SetDarknessActive(true);
            }
            else if (activeCurse == FloorCurseType.CurseOfTheUncharted)
            {
                CosmicMinimapUI.Instance?.SetCurseHideUnvisited(true);
            }
        }

        public void ClearAllCurseEffects()
        {
            activeCurse = FloorCurseType.None;
            SolarDarknessManager2D darkness = FindFirstObjectByType<SolarDarknessManager2D>();
            if (darkness != null) darkness.SetDarknessActive(false);

            CosmicMinimapUI.Instance?.SetCurseHideUnvisited(false);
        }
    }
}
