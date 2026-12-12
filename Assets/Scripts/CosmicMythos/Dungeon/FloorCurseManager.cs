using UnityEngine;

namespace CosmicMythos
{
    public enum FloorCurseType
    {
        None,
        CurseOfTheEclipse,   // Solar Darkness hazard active across the floor (Star Nodes protect you)
        CurseOfTheUncharted, // Isaac Curse of the Lost: hides unvisited rooms & special labels on Minimap
        CurseOfTheBlind,     // Isaac Curse of the Blind: masks Relic/Shop identities until claimed
        CurseOfTheUnknown,   // Isaac Curse of the Unknown: hides numeric Life / Soul Fire readouts
        CurseOfTheLabyrinth  // Isaac Curse of the Labyrinth: XL floor with +45% rooms and 2 Relic Rooms
    }

    /// <summary>
    /// Rolls and applies optional Isaac-style Floor Curses on Floor 2+.
    /// </summary>
    public class FloorCurseManager : MonoBehaviour
    {
        public static FloorCurseManager Instance { get; private set; }
        public static bool IsBlindCurseActive => Instance != null && Instance.activeCurse == FloorCurseType.CurseOfTheBlind;
        public static bool IsUnknownCurseActive => Instance != null && Instance.activeCurse == FloorCurseType.CurseOfTheUnknown;
        public static bool IsLabyrinthCurseActive => Instance != null && Instance.activeCurse == FloorCurseType.CurseOfTheLabyrinth;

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

            int roll = Random.Range(0, 5);
            activeCurse = roll == 0
                ? FloorCurseType.CurseOfTheEclipse
                : (roll == 1 ? FloorCurseType.CurseOfTheUncharted
                : (roll == 2 ? FloorCurseType.CurseOfTheBlind
                : (roll == 3 ? FloorCurseType.CurseOfTheUnknown : FloorCurseType.CurseOfTheLabyrinth)));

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
                case FloorCurseType.CurseOfTheUnknown: return "CURSE OF THE UNKNOWN — Vitals Concealed!";
                case FloorCurseType.CurseOfTheLabyrinth: return "CURSE OF THE LABYRINTH — XL Domain (+Extra Relic Room)!";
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

            RefreshHudVitalsDisplay();
        }

        public void ClearAllCurseEffects()
        {
            activeCurse = FloorCurseType.None;
            SolarDarknessManager2D darkness = FindFirstObjectByType<SolarDarknessManager2D>();
            if (darkness != null) darkness.SetDarknessActive(false);

            CosmicMinimapUI.Instance?.SetCurseHideUnvisited(false);
            RefreshHudVitalsDisplay();
        }

        private static void RefreshHudVitalsDisplay()
        {
            CosmicHUDController hud = FindFirstObjectByType<CosmicHUDController>();
            if (hud != null && hud.playerHealth != null)
            {
                hud.UpdateHealthUI(hud.playerHealth.currentHealth, hud.playerHealth.maxHealth);
                hud.UpdateSoulFireUI(hud.playerHealth.soulFire, hud.playerHealth.maxSoulFire);
            }
        }
    }
}
