using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Chapter 2 / Floor 2 Solar Darkness hazard in 2D.
    /// Player takes ticking burn damage when outside the safeLightRadius of any StarNodeTether2D.
    /// </summary>
    public class SolarDarknessManager2D : MonoBehaviour
    {
        [Header("Hazard State")]
        public bool isSolarDarknessActive = false;
        public float safeLightRadius = 4.0f;
        public float darknessDamagePerSecond = 8f;
        public float tickInterval = 0.5f;

        [Header("References")]
        public CosmicHealth playerHealth;
        public LayerMask starNodeLayer = ~0;
        public Image darknessVignetteOverlay;

        private float _tickTimer;

        private void Update()
        {
            if (!isSolarDarknessActive || playerHealth == null || !playerHealth.gameObject.activeInHierarchy)
            {
                UpdateVignette(0f);
                return;
            }

            Collider2D[] nearby = Physics2D.OverlapCircleAll(playerHealth.transform.position, safeLightRadius, starNodeLayer);
            bool isInSafeLight = false;
            for (int i = 0; i < nearby.Length; i++)
            {
                if (nearby[i].GetComponent<StarNodeTether2D>() != null)
                {
                    isInSafeLight = true;
                    break;
                }
            }

            UpdateVignette(isInSafeLight ? 0.15f : 0.75f);

            if (!isInSafeLight)
            {
                _tickTimer += Time.deltaTime;
                if (_tickTimer >= tickInterval)
                {
                    playerHealth.TakeDamage(darknessDamagePerSecond * _tickTimer, ignoreIFrames: true);
                    _tickTimer = 0f;
                }
            }
            else
            {
                _tickTimer = 0f;
            }
        }

        public void SetDarknessActive(bool active)
        {
            isSolarDarknessActive = active;
            _tickTimer = 0f;
        }

        private void UpdateVignette(float targetAlpha)
        {
            if (darknessVignetteOverlay == null) return;
            Color c = darknessVignetteOverlay.color;
            c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 5f);
            darknessVignetteOverlay.color = c;
        }
    }
}
