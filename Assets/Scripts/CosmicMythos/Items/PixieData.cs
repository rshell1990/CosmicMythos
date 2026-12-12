using UnityEngine;

namespace CosmicMythos
{
    [CreateAssetMenu(fileName = "NewPixie", menuName = "Cosmos/Pixie Companion")]
    public class PixieData : ScriptableObject
    {
        [Header("Pixie Identity")]
        public string pixieName;
        [TextArea] public string effectDescription;
        public Sprite icon;
        public Color glowColor = Color.cyan;
        public GameObject worldPickupPrefab;

        [Header("Passive Stat Tweaks")]
        public float powerBonus = 0f;
        public float cadenceBonus = 0f;
        public float moveSpeedBonus = 0f;
        public float reachBonus = 0f;
        public float fortuneBonus = 0f;

        [Header("Rule-Bending Quirk")]
        public bool refundChargeOnRoomClear = false;
        public bool boostDropRates = false;
    }
}
