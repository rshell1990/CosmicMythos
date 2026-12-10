using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Drops Shatter Sparks (Bombs) in 2D top-down space using G.
    /// </summary>
    public class ShatterSparkDeployer2D : MonoBehaviour
    {
        public GameObject shatterSparkPrefab;
        public KeyCode deployKey = KeyCode.G;

        private RunCurrencyWallet _wallet;

        private void Awake()
        {
            _wallet = GetComponent<RunCurrencyWallet>();
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            if (Input.GetKeyDown(deployKey) && shatterSparkPrefab != null && _wallet != null)
            {
                if (_wallet.TryUseShatterSpark())
                {
                    Instantiate(shatterSparkPrefab, transform.position, Quaternion.identity);
                }
            }
        }
    }
}
