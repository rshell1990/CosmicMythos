using UnityEngine;

namespace CosmicMythos
{
    public enum ChampionTrait
    {
        Crimson, // Fast speed + drops Life Heart
        Gilded,  // 2x Health + drops Cosmic Dust burst
        Azure,   // Rapid shots + drops Soul Fire
        Void     // Extra projectiles + drops Astral Key or Shatter Spark
    }

    /// <summary>
    /// Isaac-style Champion Enemy modifier: scales size, HP, speed/fire cadence,
    /// tints the enemy visually, and drops a guaranteed matching pickup on death.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class ChampionEnemy2D : MonoBehaviour
    {
        public ChampionTrait trait = ChampionTrait.Crimson;

        private CosmicHealth _health;
        private CosmicEnemyAI2D _ai;
        private EnemyLootDropper2D _loot;

        public static ChampionEnemy2D ApplyRandomChampion(GameObject enemyObj)
        {
            if (enemyObj == null) return null;

            ChampionEnemy2D champ = enemyObj.GetComponent<ChampionEnemy2D>();
            if (champ == null) champ = enemyObj.AddComponent<ChampionEnemy2D>();

            ChampionTrait rolled = (ChampionTrait)Random.Range(0, 4);
            champ.ApplyTrait(rolled);
            return champ;
        }

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            _ai = GetComponent<CosmicEnemyAI2D>();
            _loot = GetComponent<EnemyLootDropper2D>();

            if (_health != null)
            {
                _health.onDeath.AddListener(DropChampionBonus);
            }
        }

        public void ApplyTrait(ChampionTrait selectedTrait)
        {
            trait = selectedTrait;
            transform.localScale *= 1.24f;

            Color tint = GetTraitColor(trait);
            if (_health != null)
            {
                float hpMult = trait == ChampionTrait.Gilded ? 2.0f : 1.55f;
                _health.maxHealth *= hpMult;
                _health.currentHealth = _health.maxHealth;
                _health.SetBaseTint(tint);
            }

            if (_ai != null)
            {
                _ai.SetBaseTint(tint);
                _ai.SetBaseScale(transform.localScale);
                switch (trait)
                {
                    case ChampionTrait.Crimson:
                        _ai.moveSpeed *= 1.32f;
                        break;
                    case ChampionTrait.Gilded:
                        _ai.contactDamage *= 1.25f;
                        break;
                    case ChampionTrait.Azure:
                        _ai.attackCooldown *= 0.68f;
                        break;
                    case ChampionTrait.Void:
                        _ai.radialOrFanCount += 2;
                        _ai.projectileSpeed *= 1.15f;
                        break;
                }
            }
        }

        private static Color GetTraitColor(ChampionTrait t)
        {
            switch (t)
            {
                case ChampionTrait.Crimson: return new Color(1f, 0.32f, 0.32f, 1f);
                case ChampionTrait.Gilded: return new Color(1f, 0.86f, 0.25f, 1f);
                case ChampionTrait.Azure: return new Color(0.4f, 0.92f, 1f, 1f);
                case ChampionTrait.Void: return new Color(0.82f, 0.44f, 1f, 1f);
                default: return Color.white;
            }
        }

        private void DropChampionBonus()
        {
            if (_loot == null) return;

            Vector3 pos = transform.position;
            switch (trait)
            {
                case ChampionTrait.Crimson:
                    SpawnDrop(_loot.heartPickupPrefab, pos);
                    break;
                case ChampionTrait.Gilded:
                    SpawnDrop(_loot.cosmicDustPickupPrefab, pos + Vector3.left * 0.35f);
                    SpawnDrop(_loot.cosmicDustPickupPrefab, pos + Vector3.right * 0.35f);
                    SpawnDrop(_loot.cosmicDustPickupPrefab, pos + Vector3.up * 0.35f);
                    break;
                case ChampionTrait.Azure:
                    SpawnDrop(_loot.soulFirePickupPrefab, pos);
                    break;
                case ChampionTrait.Void:
                    GameObject utility = Random.value > 0.5f ? _loot.astralKeyPickupPrefab : _loot.shatterSparkPickupPrefab;
                    SpawnDrop(utility, pos);
                    break;
            }
        }

        private void SpawnDrop(GameObject prefab, Vector3 pos)
        {
            if (prefab == null) return;
            Vector2 jitter = Random.insideUnitCircle * 0.25f;
            Instantiate(prefab, pos + (Vector3)jitter, Quaternion.identity, transform.parent);
        }
    }
}
