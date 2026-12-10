using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Holds 1 Pixie by default (expandable via Relics) and orbits it in 2D XY space around the Sibling.
    /// </summary>
    public class PixieHolder : MonoBehaviour
    {
        [Header("Pixie Capacity (1 Default, Expandable via Relics)")]
        public int maxPixieSlots = 1;
        public List<PixieData> equippedPixies = new List<PixieData>();

        [Header("2D Shoulder Orbit Visual")]
        public Transform orbitCenter;
        public float orbitRadius = 1.0f;
        public float orbitSpeed = 2.6f;
        public GameObject pixieOrbVisualPrefab;

        private readonly List<GameObject> _activeOrbVisuals = new List<GameObject>();
        private SiblingStats _stats;
        private HymnDeckController _deck;

        private void Awake()
        {
            _stats = GetComponent<SiblingStats>();
            _deck = GetComponent<HymnDeckController>();
        }

        private void Start()
        {
            if (equippedPixies.Count > 0 && _activeOrbVisuals.Count == 0)
            {
                RebuildOrbVisuals();
            }
        }

        private void Update()
        {
            AnimateOrbitingPixies2D();
        }

        public void EquipPixie(PixieData newPixie, Vector3 dropPosition)
        {
            if (newPixie == null) return;

            if (equippedPixies.Count >= maxPixieSlots)
            {
                PixieData dropped = equippedPixies[0];
                equippedPixies.RemoveAt(0);
                SpawnDroppedPixiePickup(dropped, dropPosition);
            }

            equippedPixies.Add(newPixie);
            if (_stats != null) _stats.RecalculateStats();
            RebuildOrbVisuals();

            CosmicModalUIController.Instance?.ShowPickupBanner($"Pixie: {newPixie.pixieName}", newPixie.effectDescription);
        }

        public void ExpandPixieCapacity(int extraSlots = 1)
        {
            maxPixieSlots = Mathf.Max(1, maxPixieSlots + extraSlots);
        }

        public void OnRoomCleared()
        {
            if (_deck == null) return;

            for (int i = 0; i < equippedPixies.Count; i++)
            {
                if (equippedPixies[i] != null && equippedPixies[i].refundChargeOnRoomClear)
                {
                    _deck.RefundOneChargeToActiveOrFirst();
                }
            }
        }

        public bool HasDropRateBoost()
        {
            for (int i = 0; i < equippedPixies.Count; i++)
            {
                if (equippedPixies[i] != null && equippedPixies[i].boostDropRates) return true;
            }
            return false;
        }

        public void ResetForNewRun()
        {
            maxPixieSlots = 1;
            equippedPixies.Clear();
            RebuildOrbVisuals();
            if (_stats != null) _stats.RecalculateStats();
        }

        private void SpawnDroppedPixiePickup(PixieData pixie, Vector3 position)
        {
            if (pixie == null || pixie.worldPickupPrefab == null) return;

            GameObject pickup = Instantiate(pixie.worldPickupPrefab, position, Quaternion.identity);
            if (pickup.TryGetComponent(out PixiePickup2D worldItem))
            {
                worldItem.pixieData = pixie;
                worldItem.StartPickupCooldown(1.25f);
            }
        }

        private void RebuildOrbVisuals()
        {
            for (int i = 0; i < _activeOrbVisuals.Count; i++)
            {
                if (_activeOrbVisuals[i] != null) Destroy(_activeOrbVisuals[i]);
            }
            _activeOrbVisuals.Clear();

            if (pixieOrbVisualPrefab == null) return;

            for (int i = 0; i < equippedPixies.Count; i++)
            {
                GameObject orb = Instantiate(pixieOrbVisualPrefab, transform.position, Quaternion.identity);
                if (orb.TryGetComponent(out SpriteRenderer sr))
                {
                    sr.color = equippedPixies[i].glowColor;
                }
                _activeOrbVisuals.Add(orb);
            }
        }

        private void AnimateOrbitingPixies2D()
        {
            if (_activeOrbVisuals.Count == 0) return;

            Vector2 center = orbitCenter != null ? (Vector2)orbitCenter.position : (Vector2)transform.position;

            for (int i = 0; i < _activeOrbVisuals.Count; i++)
            {
                if (_activeOrbVisuals[i] == null) continue;

                float angleOffset = (Mathf.PI * 2f / _activeOrbVisuals.Count) * i;
                float angle = (Time.time * orbitSpeed) + angleOffset;
                Vector2 targetPos = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * orbitRadius;

                _activeOrbVisuals[i].transform.position = Vector2.Lerp(
                    _activeOrbVisuals[i].transform.position,
                    targetPos,
                    Time.deltaTime * 10f
                );
            }
        }
    }
}
