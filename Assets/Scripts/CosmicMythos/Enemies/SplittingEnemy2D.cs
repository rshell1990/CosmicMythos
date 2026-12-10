using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Chapter 1 Isaac-style splitting enemy (like Fistula/Envy):
    /// On death, splits into 2 smaller enemies that inherit remaining split generations.
    /// </summary>
    [RequireComponent(typeof(CosmicHealth))]
    public class SplittingEnemy2D : MonoBehaviour
    {
        public GameObject splitChildPrefab;
        public int splitCount = 2;
        public int remainingSplits = 2;
        public float childScale = 0.72f;
        public float childHealthMultiplier = 0.55f;

        private void Awake()
        {
            GetComponent<CosmicHealth>().onDeath.AddListener(HandleSplitOnDeath);
        }

        private void HandleSplitOnDeath()
        {
            if (remainingSplits <= 0 || splitChildPrefab == null) return;

            IslandCombatController2D parentRoom = GetComponentInParent<IslandCombatController2D>();

            for (int i = 0; i < splitCount; i++)
            {
                float angle = (360f / splitCount) * i + Random.Range(-25f, 25f);
                Vector2 offset = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * 0.55f;

                GameObject child = Instantiate(
                    splitChildPrefab,
                    (Vector2)transform.position + offset,
                    Quaternion.identity,
                    parentRoom != null ? parentRoom.transform : null
                );
                child.transform.localScale = transform.localScale * childScale;

                if (child.TryGetComponent(out CosmicHealth childHp))
                {
                    CosmicHealth myHp = GetComponent<CosmicHealth>();
                    childHp.maxHealth = Mathf.Max(15f, myHp.maxHealth * childHealthMultiplier);
                    childHp.currentHealth = childHp.maxHealth;
                }

                if (child.TryGetComponent(out SplittingEnemy2D childSplit))
                {
                    childSplit.remainingSplits = remainingSplits - 1;
                }

                if (parentRoom != null)
                {
                    parentRoom.RegisterSpawnedEnemy(child);
                }
            }
        }
    }
}
