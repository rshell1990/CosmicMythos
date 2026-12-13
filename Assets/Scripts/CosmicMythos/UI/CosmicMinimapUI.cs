using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CosmicMythos
{
    /// <summary>
    /// Renders visited and adjacent revealed rooms plus connecting bridge lines on the top-right 2D grid minimap.
    /// </summary>
    public class CosmicMinimapUI : MonoBehaviour
    {
        public static CosmicMinimapUI Instance { get; private set; }

        [Header("References")]
        public CosmicFloorGenerator2D floorGenerator;
        public RectTransform mapContainer;
        public GameObject roomTilePrefab;
        public GameObject bridgeLinePrefab;

        [Header("Expand Toggle (M Key)")]
        public KeyCode toggleExpandKey = KeyCode.M;
        public float expandedScale = 1.85f;
        public Vector2 expandedAnchoredPos = new Vector2(0f, 0f);

        [Header("Layout & Colors")]
        public float cellSpacing = 22f;
        public float bridgeThickness = 3f;
        public Color bridgeColor = new Color(0.75f, 0.8f, 0.9f, 0.8f);
        public Color currentRoomColor = new Color(1f, 0.85f, 0.25f, 1f);
        public Color visitedRoomColor = new Color(0.55f, 0.65f, 0.8f, 0.95f);
        public Color unvisitedRevealedColor = new Color(0.28f, 0.32f, 0.42f, 0.75f);
        public Color startRoomColor = new Color(0.25f, 0.75f, 1f, 1f);
        public Color bossRoomColor = new Color(0.95f, 0.25f, 0.3f, 1f);
        public Color minibossRoomColor = new Color(0.95f, 0.55f, 0.2f, 1f);
        public Color relicRoomColor = new Color(0.3f, 0.9f, 0.7f, 1f);
        public Color shopRoomColor = new Color(0.35f, 0.85f, 0.45f, 1f);
        public Color prayerRoomColor = new Color(0.75f, 0.55f, 1f, 1f);
        public Color secretRoomColor = new Color(0.55f, 0.95f, 0.85f, 0.9f);
        public Color sanctumRoomColor = new Color(0.42f, 0.88f, 1f, 1f);
        public Color curseRoomColor = new Color(0.88f, 0.16f, 0.28f, 1f);
        public Color arcadeRoomColor = new Color(1f, 0.78f, 0.25f, 1f);

        private readonly Dictionary<Vector2Int, Image> _spawnedTiles = new Dictionary<Vector2Int, Image>();
        private readonly List<(Vector2Int a, Vector2Int b, Image line)> _spawnedBridges = new List<(Vector2Int, Vector2Int, Image)>();
        private bool _isExpanded;
        private bool _curseHideUnvisited;
        private Vector2 _compactAnchoredPos;
        private Vector2 _compactAnchorMin;
        private Vector2 _compactAnchorMax;

        private void Awake()
        {
            Instance = this;
            if (mapContainer != null)
            {
                _compactAnchoredPos = mapContainer.anchoredPosition;
                _compactAnchorMin = mapContainer.anchorMin;
                _compactAnchorMax = mapContainer.anchorMax;
            }
        }

        private void Update()
        {
            if (Time.timeScale > 0f && Input.GetKeyDown(toggleExpandKey))
            {
                ToggleExpand();
            }
        }

        public void ToggleExpand()
        {
            if (mapContainer == null) return;
            _isExpanded = !_isExpanded;

            if (_isExpanded)
            {
                mapContainer.anchorMin = new Vector2(0.5f, 0.5f);
                mapContainer.anchorMax = new Vector2(0.5f, 0.5f);
                mapContainer.anchoredPosition = expandedAnchoredPos;
                mapContainer.localScale = Vector3.one * expandedScale;
            }
            else
            {
                mapContainer.anchorMin = _compactAnchorMin;
                mapContainer.anchorMax = _compactAnchorMax;
                mapContainer.anchoredPosition = _compactAnchoredPos;
                mapContainer.localScale = Vector3.one;
            }
        }

        public void SetCurseHideUnvisited(bool hide)
        {
            _curseHideUnvisited = hide;
            RefreshTileStates();
        }

        private void OnEnable()
        {
            if (floorGenerator != null)
            {
                floorGenerator.OnFloorGenerated += RebuildMinimap;
                floorGenerator.OnMapUpdated += RefreshTileStates;
            }
        }

        private void OnDisable()
        {
            if (floorGenerator != null)
            {
                floorGenerator.OnFloorGenerated -= RebuildMinimap;
                floorGenerator.OnMapUpdated -= RefreshTileStates;
            }
        }

        private void Start()
        {
            RebuildMinimap();
        }

        public void RebuildMinimap()
        {
            if (floorGenerator == null || mapContainer == null || roomTilePrefab == null) return;

            foreach (Transform child in mapContainer)
            {
                Destroy(child.gameObject);
            }
            _spawnedTiles.Clear();
            _spawnedBridges.Clear();

            Vector2Int center = new Vector2Int(floorGenerator.gridSize / 2, floorGenerator.gridSize / 2);

            // 1. Spawn bridge connectors behind tiles
            foreach (var kvp in floorGenerator.Grid)
            {
                CosmicFloorGenerator2D.RoomNode node = kvp.Value;
                if (node.type == RoomType.Secret) continue;

                TrySpawnBridgeLine(node.gridPos, node.gridPos + Vector2Int.up, center, false);
                TrySpawnBridgeLine(node.gridPos, node.gridPos + Vector2Int.right, center, true);
            }

            // 2. Spawn room tiles
            foreach (var kvp in floorGenerator.Grid)
            {
                GameObject tileObj = Instantiate(roomTilePrefab, mapContainer);
                if (tileObj.TryGetComponent(out RectTransform rt))
                {
                    rt.anchoredPosition = GridToAnchored(kvp.Key, center);
                }

                TextMeshProUGUI badge = tileObj.GetComponentInChildren<TextMeshProUGUI>(true);
                if (badge != null)
                {
                    badge.text = GetRoomShortLabel(kvp.Value.type);
                }

                if (tileObj.TryGetComponent(out Image img))
                {
                    _spawnedTiles[kvp.Key] = img;
                }
            }

            RefreshTileStates();
        }

        private void TrySpawnBridgeLine(Vector2Int a, Vector2Int b, Vector2Int center, bool horizontal)
        {
            if (!floorGenerator.Grid.TryGetValue(b, out var nodeB) || nodeB.type == RoomType.Secret) return;

            GameObject lineObj;
            if (bridgeLinePrefab != null)
            {
                lineObj = Instantiate(bridgeLinePrefab, mapContainer);
            }
            else
            {
                lineObj = new GameObject($"MiniBridge_{a}_{b}", typeof(RectTransform), typeof(Image));
                lineObj.transform.SetParent(mapContainer, false);
            }

            if (lineObj.TryGetComponent(out RectTransform rt))
            {
                Vector2 posA = GridToAnchored(a, center);
                Vector2 posB = GridToAnchored(b, center);
                rt.anchoredPosition = (posA + posB) * 0.5f;
                rt.sizeDelta = horizontal
                    ? new Vector2(cellSpacing, bridgeThickness)
                    : new Vector2(bridgeThickness, cellSpacing);
            }

            if (lineObj.TryGetComponent(out Image img))
            {
                img.color = bridgeColor;
                _spawnedBridges.Add((a, b, img));
            }
        }

        public void RefreshTileStates()
        {
            if (floorGenerator == null) return;

            foreach (var bridge in _spawnedBridges)
            {
                bool show = floorGenerator.Grid.TryGetValue(bridge.a, out var nodeA)
                    && floorGenerator.Grid.TryGetValue(bridge.b, out var nodeB)
                    && (nodeA.visited || nodeB.visited)
                    && nodeA.revealed
                    && nodeB.revealed;

                if (bridge.line != null) bridge.line.enabled = show;
            }

            foreach (var kvp in _spawnedTiles)
            {
                if (!floorGenerator.Grid.TryGetValue(kvp.Key, out CosmicFloorGenerator2D.RoomNode node)) continue;

                Image img = kvp.Value;
                bool visible = _curseHideUnvisited
                    ? (kvp.Key == floorGenerator.CurrentPlayerGridPos || node.visited)
                    : node.revealed;

                img.enabled = visible;

                TextMeshProUGUI badge = img.GetComponentInChildren<TextMeshProUGUI>(true);
                if (badge != null) badge.enabled = visible && !_curseHideUnvisited;

                if (!visible) continue;

                if (kvp.Key == floorGenerator.CurrentPlayerGridPos)
                {
                    img.color = currentRoomColor;
                }
                else if (node.visited)
                {
                    img.color = GetRoomAccentColor(node.type, visitedRoomColor);
                }
                else
                {
                    img.color = GetRoomAccentColor(node.type, unvisitedRevealedColor);
                }
            }
        }

        private Vector2 GridToAnchored(Vector2Int pos, Vector2Int center)
        {
            return new Vector2((pos.x - center.x) * cellSpacing, (pos.y - center.y) * cellSpacing);
        }

        private static string GetRoomShortLabel(RoomType type)
        {
            switch (type)
            {
                case RoomType.Start: return "ST";
                case RoomType.Boss: return "BS";
                case RoomType.Miniboss: return "MB";
                case RoomType.Relic: return "RL";
                case RoomType.Shop: return "SH";
                case RoomType.Prayer: return "PR";
                case RoomType.Secret: return "?";
                case RoomType.Sanctum: return "*";
                case RoomType.Curse: return "C";
                case RoomType.Arcade: return "$";
                default: return "";
            }
        }

        private Color GetRoomAccentColor(RoomType type, Color fallback)
        {
            switch (type)
            {
                case RoomType.Start: return startRoomColor;
                case RoomType.Boss: return bossRoomColor;
                case RoomType.Miniboss: return minibossRoomColor;
                case RoomType.Relic: return relicRoomColor;
                case RoomType.Shop: return shopRoomColor;
                case RoomType.Prayer: return prayerRoomColor;
                case RoomType.Secret: return secretRoomColor;
                case RoomType.Sanctum: return sanctumRoomColor;
                case RoomType.Curse: return curseRoomColor;
                case RoomType.Arcade: return arcadeRoomColor;
                default: return fallback;
            }
        }
    }
}
