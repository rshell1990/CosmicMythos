using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Gives each of the 5 playable Siblings a distinct signature combat mechanic:
    /// - Death: Every 8th cast spawns a Star Node at your feet.
    /// - Life: Firing & taking hits build Rage; >=80 Rage grants +30% Power & Cadence while draining 1.5 HP/s (min 1 HP).
    /// - Elements: Cycles Magma (+25% Power) -> Water (+25% Velocity) -> Wind (+20% Cadence) -> Earth (+1 Bounce).
    /// - Fate: Every 4th cast is a 1.85x Golden Crit volley.
    /// - Dreams: Dashing spawns an AstralDecoy2D mirage drawing enemy aggro and bursting on expire.
    /// </summary>
    public class SiblingSignaturePassive : MonoBehaviour
    {
        public enum ElementalStance { Magma, Water, Wind, Earth }

        [Header("Active Sibling Aspect")]
        public GodAspect activeAspect = GodAspect.Death;

        [Header("Aspect Prefabs")]
        public GameObject starNodePrefab;
        public GameObject astralDecoyPrefab;

        [Header("Runtime Signature State")]
        public float lifeRage = 0f;
        public ElementalStance elementalStance = ElementalStance.Magma;
        public int castCounter = 0;

        private CosmicHealth _health;
        private float _rageDrainTimer;

        private void Awake()
        {
            _health = GetComponent<CosmicHealth>();
            if (_health != null)
            {
                _health.onHealthChanged.AddListener(OnHealthChanged);
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            if (activeAspect == GodAspect.Life && lifeRage > 0f)
            {
                if (lifeRage >= 80f && _health != null && _health.currentHealth > 2f)
                {
                    _rageDrainTimer += Time.deltaTime;
                    if (_rageDrainTimer >= 0.5f)
                    {
                        float drain = Mathf.Min(0.75f, _health.currentHealth - 1f);
                        if (drain > 0f) _health.TakeDamage(drain, ignoreIFrames: true, bypassSoulFire: true);
                        _rageDrainTimer = 0f;
                    }
                }
                lifeRage = Mathf.Max(0f, lifeRage - Time.deltaTime * 6f);
            }
        }

        private void OnHealthChanged(float current, float max)
        {
            if (activeAspect == GodAspect.Life)
            {
                lifeRage = Mathf.Min(100f, lifeRage + 12f);
            }
        }

        public void ResetForAspect(GodAspect aspect)
        {
            activeAspect = aspect;
            lifeRage = 0f;
            elementalStance = ElementalStance.Magma;
            castCounter = 0;
        }

        public void OnBeforeFireVolley(
            out float damageMult,
            out float speedMult,
            out float recastMult,
            out int bonusBounce,
            out bool isGoldenCrit)
        {
            damageMult = 1f;
            speedMult = 1f;
            recastMult = 1f;
            bonusBounce = 0;
            isGoldenCrit = false;

            castCounter++;

            switch (activeAspect)
            {
                case GodAspect.Death:
                    if (castCounter % 8 == 0 && starNodePrefab != null)
                    {
                        Instantiate(starNodePrefab, transform.position, Quaternion.identity);
                    }
                    break;

                case GodAspect.Life:
                    lifeRage = Mathf.Min(100f, lifeRage + 8f);
                    if (lifeRage >= 80f)
                    {
                        damageMult = 1.3f;
                        recastMult = 0.72f;
                    }
                    break;

                case GodAspect.Elements:
                    if (castCounter % 5 == 0)
                    {
                        elementalStance = (ElementalStance)(((int)elementalStance + 1) % 4);
                    }
                    if (elementalStance == ElementalStance.Magma) damageMult = 1.25f;
                    else if (elementalStance == ElementalStance.Water) speedMult = 1.25f;
                    else if (elementalStance == ElementalStance.Wind) recastMult = 0.8f;
                    else if (elementalStance == ElementalStance.Earth) bonusBounce = 1;
                    break;

                case GodAspect.Fate:
                    if (castCounter % 4 == 0)
                    {
                        damageMult = 1.85f;
                        isGoldenCrit = true;
                    }
                    break;
            }
        }

        public void OnSiblingDash(Vector3 dashStartPos)
        {
            if (activeAspect == GodAspect.Dreams && astralDecoyPrefab != null)
            {
                Instantiate(astralDecoyPrefab, dashStartPos, Quaternion.identity);
            }
        }

        public string GetHudStatusText()
        {
            switch (activeAspect)
            {
                case GodAspect.Death:
                    return $"Star Tear: {castCounter % 8}/8";
                case GodAspect.Life:
                    string state = lifeRage >= 80f ? "OVERHEAT!" : $"{Mathf.RoundToInt(lifeRage)}%";
                    return $"Rage: {state}";
                case GodAspect.Elements:
                    return $"Stance: {elementalStance}";
                case GodAspect.Fate:
                    int shotsLeft = 4 - (castCounter % 4);
                    return shotsLeft == 4 ? "Crit: READY!" : $"Crit in: {shotsLeft}";
                case GodAspect.Dreams:
                    return AstralDecoy2D.ActiveDecoy != null ? "Mirage: ACTIVE" : "Mirage: Dash Ready";
                default:
                    return string.Empty;
            }
        }
    }
}
