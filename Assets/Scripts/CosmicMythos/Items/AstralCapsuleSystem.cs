using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    public enum AstralCapsuleEffect
    {
        CadenceUp,
        PowerUp,
        MoveSpeedUp,
        FullLife,
        SoulKindling,
        VoidTelepill,
        FortuneUp,
        VoidKindling
    }

    /// <summary>
    /// Isaac-style unidentified Pill table per run ("Astral Capsules"):
    /// Maps 6 capsule colors to shuffled effects each run and tracks which colors
    /// have been identified by consuming them.
    /// </summary>
    public class AstralCapsuleSystem : MonoBehaviour
    {
        public static AstralCapsuleSystem Instance { get; private set; }

        public const int CapsuleColorCount = 8;

        private static readonly string[] ColorNames =
        {
            "Cyan-Gold",
            "Violet-Silver",
            "Crimson-Ash",
            "Emerald-Mist",
            "Amber-Obsidian",
            "Indigo-Pearl",
            "Obsidian-Rose",
            "Solar-Ivory"
        };

        private static readonly Color[] ColorSwatches =
        {
            new Color(0.45f, 0.95f, 1f, 1f),
            new Color(0.82f, 0.62f, 1f, 1f),
            new Color(1f, 0.42f, 0.45f, 1f),
            new Color(0.45f, 0.96f, 0.68f, 1f),
            new Color(1f, 0.78f, 0.32f, 1f),
            new Color(0.55f, 0.68f, 1f, 1f),
            new Color(0.75f, 0.28f, 0.58f, 1f),
            new Color(1f, 0.95f, 0.65f, 1f)
        };

        private readonly AstralCapsuleEffect[] _mappedEffects = new AstralCapsuleEffect[CapsuleColorCount];
        private readonly bool[] _identified = new bool[CapsuleColorCount];

        public static AstralCapsuleSystem GetOrEnsureInstance()
        {
            if (Instance != null) return Instance;
            GameObject go = new GameObject("AstralCapsuleSystem");
            return go.AddComponent<AstralCapsuleSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            ResetTableForNewRun();
        }

        public void ResetTableForNewRun()
        {
            List<AstralCapsuleEffect> pool = new List<AstralCapsuleEffect>
            {
                AstralCapsuleEffect.CadenceUp,
                AstralCapsuleEffect.PowerUp,
                AstralCapsuleEffect.MoveSpeedUp,
                AstralCapsuleEffect.FullLife,
                AstralCapsuleEffect.SoulKindling,
                AstralCapsuleEffect.VoidTelepill,
                AstralCapsuleEffect.FortuneUp,
                AstralCapsuleEffect.VoidKindling
            };

            for (int i = 0; i < CapsuleColorCount; i++)
            {
                int idx = Random.Range(0, pool.Count);
                _mappedEffects[i] = pool[idx];
                pool.RemoveAt(idx);
                _identified[i] = false;
            }
        }

        public bool IsIdentified(int colorIndex)
        {
            int idx = Mathf.Clamp(colorIndex, 0, CapsuleColorCount - 1);
            return _identified[idx];
        }

        public string GetDisplayName(int colorIndex)
        {
            int idx = Mathf.Clamp(colorIndex, 0, CapsuleColorCount - 1);
            bool phd = SiblingInventory.HasPositiveCapsules;
            AstralCapsuleEffect resolved = phd && _mappedEffects[idx] == AstralCapsuleEffect.VoidTelepill
                ? AstralCapsuleEffect.PowerUp
                : _mappedEffects[idx];
            return (_identified[idx] || phd)
                ? $"{GetEffectTitle(resolved)} Capsule"
                : $"??? Capsule ({ColorNames[idx]})";
        }

        public Color GetColorSwatch(int colorIndex)
        {
            int idx = Mathf.Clamp(colorIndex, 0, CapsuleColorCount - 1);
            return ColorSwatches[idx];
        }

        public void ConsumeCapsule(int colorIndex, GameObject player)
        {
            if (player == null) return;
            int idx = Mathf.Clamp(colorIndex, 0, CapsuleColorCount - 1);

            _identified[idx] = true;
            AstralCapsuleEffect effect = _mappedEffects[idx];
            if (SiblingInventory.HasPositiveCapsules && effect == AstralCapsuleEffect.VoidTelepill)
            {
                effect = AstralCapsuleEffect.PowerUp;
            }

            SiblingStats stats = player.GetComponent<SiblingStats>();
            CosmicHealth health = player.GetComponent<CosmicHealth>();
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            switch (effect)
            {
                case AstralCapsuleEffect.CadenceUp:
                    if (stats != null)
                    {
                        stats.capsuleCadenceBonus += 0.18f;
                        stats.RecalculateStats();
                    }
                    break;

                case AstralCapsuleEffect.PowerUp:
                    if (stats != null)
                    {
                        stats.capsulePowerBonus += 2.5f;
                        stats.RecalculateStats();
                    }
                    break;

                case AstralCapsuleEffect.MoveSpeedUp:
                    if (stats != null)
                    {
                        stats.capsuleMoveSpeedBonus += 0.8f;
                        stats.RecalculateStats();
                    }
                    break;

                case AstralCapsuleEffect.FullLife:
                    if (health != null)
                    {
                        if (health.currentHealth < health.maxHealth)
                        {
                            health.Heal(health.maxHealth);
                        }
                        else
                        {
                            health.AddSoulFire(15f);
                        }
                    }
                    break;

                case AstralCapsuleEffect.SoulKindling:
                    if (health != null)
                    {
                        health.AddSoulFire(25f);
                    }
                    break;

                case AstralCapsuleEffect.VoidTelepill:
                    TeleportToRandomFloorRoom(player, rb);
                    break;

                case AstralCapsuleEffect.FortuneUp:
                    if (stats != null)
                    {
                        stats.capsuleFortuneBonus += 1.5f;
                        stats.RecalculateStats();
                    }
                    break;

                case AstralCapsuleEffect.VoidKindling:
                    if (health != null)
                    {
                        health.AddVoidAsh(25f);
                    }
                    break;
            }

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(player.transform.position, ColorSwatches[idx], 12, 4.6f, 0.35f, 0.28f);
            CosmicModalUIController.Instance?.ShowPickupBanner(
                $"CAPSULE: {GetEffectTitle(effect)}",
                GetEffectDescription(effect)
            );
        }

        private static void TeleportToRandomFloorRoom(GameObject player, Rigidbody2D rb)
        {
            IslandCombatController2D[] rooms = FindObjectsByType<IslandCombatController2D>(FindObjectsSortMode.None);
            if (rooms == null || rooms.Length == 0) return;

            IslandCombatController2D picked = rooms[Random.Range(0, rooms.Length)];
            Vector2 dest = picked.transform.position;
            if (rb != null) rb.position = dest;
            else player.transform.position = dest;
        }

        private static string GetEffectTitle(AstralCapsuleEffect effect)
        {
            switch (effect)
            {
                case AstralCapsuleEffect.CadenceUp: return "Cadence Up";
                case AstralCapsuleEffect.PowerUp: return "Power Up";
                case AstralCapsuleEffect.MoveSpeedUp: return "Velocity Step";
                case AstralCapsuleEffect.FullLife: return "Mother's Pulse";
                case AstralCapsuleEffect.SoulKindling: return "Soul Kindling";
                case AstralCapsuleEffect.VoidTelepill: return "Void Warp";
                case AstralCapsuleEffect.FortuneUp: return "Fortune Up";
                case AstralCapsuleEffect.VoidKindling: return "Void Kindling";
                default: return effect.ToString();
            }
        }

        private static string GetEffectDescription(AstralCapsuleEffect effect)
        {
            switch (effect)
            {
                case AstralCapsuleEffect.CadenceUp: return "+0.18 Recast Cadence for this run.";
                case AstralCapsuleEffect.PowerUp: return "+2.5 Base Power for this run.";
                case AstralCapsuleEffect.MoveSpeedUp: return "+0.8 Move Speed for this run.";
                case AstralCapsuleEffect.FullLife: return "Full Life restored (or +15 Soul Fire at full Life).";
                case AstralCapsuleEffect.SoulKindling: return "Grants +25 Soul Fire shield health.";
                case AstralCapsuleEffect.VoidTelepill: return "Warped to a random chamber on this floor!";
                case AstralCapsuleEffect.FortuneUp: return "+1.5 Fortune (Luck) for this run.";
                case AstralCapsuleEffect.VoidKindling: return "Grants +25 Void Ash (explosive dark shield).";
                default: return string.Empty;
            }
        }
    }
}
