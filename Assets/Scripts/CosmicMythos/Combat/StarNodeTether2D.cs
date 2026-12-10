using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Chapter 2 Star Node in 2D top-down space. Automatically tethers to nearby Star Nodes
    /// using LineRenderers and damages enemies crossing the constellation beams.
    /// </summary>
    public class StarNodeTether2D : MonoBehaviour
    {
        [Header("Constellation Settings")]
        public float maxTetherDistance = 10f;
        public int maxConnections = 3;
        public float nodeLifetime = 15f;

        [Header("Beam Damage")]
        public float beamDamagePerSecond = 18f;
        public float beamHitRadius = 0.45f;
        public LayerMask enemyLayer = ~0;

        [Header("2D Visuals")]
        public Material constellationBeamMaterial;
        public float beamWidth = 0.12f;
        public int beamSortingOrder = 2;

        private static readonly List<StarNodeTether2D> _activeStars = new List<StarNodeTether2D>();
        private static readonly HashSet<CosmicHealth> _damagedThisTick = new HashSet<CosmicHealth>();

        private readonly List<StarNodeTether2D> _connectedNeighbors = new List<StarNodeTether2D>();
        private readonly List<LineRenderer> _beamRenderers = new List<LineRenderer>();
        private float _lifeTimer;
        private float _damageTickTimer;

        private void OnEnable()
        {
            _activeStars.Add(this);
            RebuildAllConstellations();
        }

        private void OnDisable()
        {
            _activeStars.Remove(this);
            ClearBeams();
            RebuildAllConstellations();
        }

        private void Update()
        {
            _lifeTimer += Time.deltaTime;
            if (_lifeTimer >= nodeLifetime)
            {
                Destroy(gameObject);
                return;
            }

            UpdateBeamPositions();
            EvaluateBeamCollisions();
        }

        private static void RebuildAllConstellations()
        {
            for (int i = 0; i < _activeStars.Count; i++)
            {
                if (_activeStars[i] != null) _activeStars[i].FindNeighborsAndBuildBeams();
            }
        }

        private void FindNeighborsAndBuildBeams()
        {
            ClearBeams();

            List<StarNodeTether2D> candidates = new List<StarNodeTether2D>();
            for (int i = 0; i < _activeStars.Count; i++)
            {
                StarNodeTether2D other = _activeStars[i];
                if (other == null || other == this) continue;

                float dist = Vector2.Distance(transform.position, other.transform.position);
                if (dist <= maxTetherDistance)
                {
                    candidates.Add(other);
                }
            }

            candidates.Sort((a, b) =>
                Vector2.Distance(transform.position, a.transform.position)
                .CompareTo(Vector2.Distance(transform.position, b.transform.position)));

            int limit = Mathf.Min(maxConnections, candidates.Count);
            for (int i = 0; i < limit; i++)
            {
                StarNodeTether2D target = candidates[i];
                if (GetInstanceID() < target.GetInstanceID())
                {
                    _connectedNeighbors.Add(target);
                    CreateBeamRenderer(target);
                }
            }
        }

        private void CreateBeamRenderer(StarNodeTether2D target)
        {
            GameObject beamObj = new GameObject($"StarTether_to_{target.name}");
            beamObj.transform.SetParent(transform);

            LineRenderer lr = beamObj.AddComponent<LineRenderer>();
            if (constellationBeamMaterial != null) lr.material = constellationBeamMaterial;
            lr.startWidth = beamWidth;
            lr.endWidth = beamWidth;
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.sortingOrder = beamSortingOrder;
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, target.transform.position);

            _beamRenderers.Add(lr);
        }

        private void UpdateBeamPositions()
        {
            for (int i = 0; i < _connectedNeighbors.Count; i++)
            {
                if (_connectedNeighbors[i] == null || _beamRenderers[i] == null) continue;
                _beamRenderers[i].SetPosition(0, transform.position);
                _beamRenderers[i].SetPosition(1, _connectedNeighbors[i].transform.position);
            }
        }

        private void EvaluateBeamCollisions()
        {
            _damageTickTimer += Time.deltaTime;
            if (_damageTickTimer < 0.2f) return;

            float tickDamage = beamDamagePerSecond * _damageTickTimer;
            _damageTickTimer = 0f;

            for (int i = 0; i < _connectedNeighbors.Count; i++)
            {
                StarNodeTether2D neighbor = _connectedNeighbors[i];
                if (neighbor == null) continue;

                Vector2 start = transform.position;
                Vector2 end = neighbor.transform.position;
                Vector2 delta = end - start;
                float distance = delta.magnitude;
                if (distance < 0.01f) continue;

                _damagedThisTick.Clear();
                RaycastHit2D[] hits = Physics2D.CircleCastAll(start, beamHitRadius, delta / distance, distance, enemyLayer);
                for (int h = 0; h < hits.Length; h++)
                {
                    Collider2D col = hits[h].collider;
                    if (col != null && col.CompareTag("Enemy") && col.TryGetComponent(out CosmicHealth enemyHealth))
                    {
                        if (_damagedThisTick.Add(enemyHealth))
                        {
                            enemyHealth.TakeDamage(tickDamage);
                        }
                    }
                }
            }
        }

        private void ClearBeams()
        {
            _connectedNeighbors.Clear();
            for (int i = 0; i < _beamRenderers.Count; i++)
            {
                if (_beamRenderers[i] != null) Destroy(_beamRenderers[i].gameObject);
            }
            _beamRenderers.Clear();
        }
    }
}
