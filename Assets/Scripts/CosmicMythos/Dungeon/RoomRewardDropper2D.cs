using System;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Weighted Isaac-style room-clear loot table spawned when a combat room clears.
    /// Rolls across Cosmic Dust, Hearts, Soul Fire, Keys, Shatter Sparks, Echoes, and Pixies.
    /// </summary>
    public class RoomRewardDropper2D : MonoBehaviour
    {
        [Serializable]
        public class WeightedPrefabEntry
        {
            public string label;
            public GameObject prefab;
            public float weight = 1f;
        }

        [Header("Standard Pickup Entries")]
        public List<WeightedPrefabEntry> rewardEntries = new List<WeightedPrefabEntry>();

        [Header("Optional Random Echo / Pixie Rolls")]
        public GameObject echoWorldPickupPrefab;
        public List<EchoConsumableData> echoPool = new List<EchoConsumableData>();
        public float echoWeight = 0.6f;

        public GameObject pixieWorldPickupPrefab;
        public List<PixieData> pixiePool = new List<PixieData>();
        public float pixieWeight = 0.35f;

        [Range(0f, 1f)] public float emptyRoomChance = 0.12f;

        private void Start()
        {
            RollAndSpawnReward();
            Destroy(gameObject);
        }

        private void RollAndSpawnReward()
        {
            float dropBoost = 1f;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (player.TryGetComponent(out PixieHolder pixie) && pixie.HasDropRateBoost())
                {
                    dropBoost += 0.45f;
                }
                if (player.TryGetComponent(out SiblingStats stats) && stats.Fortune > 0f)
                {
                    dropBoost += stats.Fortune * 0.08f;
                }
            }

            if (UnityEngine.Random.value < (emptyRoomChance / dropBoost))
            {
                return;
            }

            float totalWeight = 0f;
            for (int i = 0; i < rewardEntries.Count; i++)
            {
                if (rewardEntries[i].prefab != null && rewardEntries[i].weight > 0f)
                {
                    totalWeight += rewardEntries[i].weight;
                }
            }

            bool canEcho = echoWorldPickupPrefab != null && echoPool.Count > 0 && echoWeight > 0f;
            bool canPixie = pixieWorldPickupPrefab != null && pixiePool.Count > 0 && pixieWeight > 0f;

            if (canEcho) totalWeight += echoWeight;
            if (canPixie) totalWeight += pixieWeight;

            if (totalWeight <= 0f) return;

            float roll = UnityEngine.Random.Range(0f, totalWeight);
            float cursor = 0f;

            for (int i = 0; i < rewardEntries.Count; i++)
            {
                var entry = rewardEntries[i];
                if (entry.prefab == null || entry.weight <= 0f) continue;

                cursor += entry.weight;
                if (roll <= cursor)
                {
                    Instantiate(entry.prefab, transform.position, Quaternion.identity);
                    return;
                }
            }

            if (canEcho)
            {
                cursor += echoWeight;
                if (roll <= cursor)
                {
                    GameObject echoObj = Instantiate(echoWorldPickupPrefab, transform.position, Quaternion.identity);
                    if (echoObj.TryGetComponent(out EchoWorldPickup2D pickup))
                    {
                        pickup.echoData = echoPool[UnityEngine.Random.Range(0, echoPool.Count)];
                    }
                    return;
                }
            }

            if (canPixie)
            {
                GameObject pixieObj = Instantiate(pixieWorldPickupPrefab, transform.position, Quaternion.identity);
                if (pixieObj.TryGetComponent(out PixiePickup2D pickup))
                {
                    pickup.pixieData = pixiePool[UnityEngine.Random.Range(0, pixiePool.Count)];
                }
            }
        }
    }
}
