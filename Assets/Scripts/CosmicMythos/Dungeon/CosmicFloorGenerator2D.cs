using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Generates a 2D top-down (XY plane) roguelike floor themed after one of the 5 Gods.
    /// Floor 1 & 2 share a God theme (with Floor 2 scaling +35% larger and unlocking the Shop Forge).
    /// </summary>
    public class CosmicFloorGenerator2D : MonoBehaviour
    {
        public class RoomNode
        {
            public Vector2Int gridPos;
            public RoomType type;
            public GameObject instance;
            public int distanceFromStart;
            public bool visited;
            public bool revealed;
            public List<Vector2Int> neighbors = new List<Vector2Int>();
        }

        [Serializable]
        public class GodThemePrefabs
        {
            public GodAspect god;
            public GameObject startRoomPrefab;
            public GameObject[] standardRoomPrefabs;
            public GameObject minibossRoomPrefab;
            public GameObject relicRoomPrefab;
            public GameObject shopRoomPrefab;
            public GameObject prayerRoomPrefab;
            public GameObject bossRoomPrefab;
            public GameObject secretRoomPrefab;
            public GameObject sanctumRoomPrefab;
            public GameObject curseRoomPrefab;
            public GameObject arcadeRoomPrefab;
        }

        public static int SkippedRelicRooms = 0;

        [Header("Run & Floor Progression")]
        public int currentFloor = 1;
        public GodAspect activeGodTheme = GodAspect.Life;
        public int gridSize = 11;
        public int baseFloor1RoomCount = 12;
        public float roomSpacing = 28f;
        public int seed = 0;

        [Header("Themed 2D Island Prefab Sets (1 per GodAspect)")]
        public List<GodThemePrefabs> godThemes = new List<GodThemePrefabs>();
        public GameObject lightBridgePrefab;

        private readonly Dictionary<Vector2Int, RoomNode> _grid = new Dictionary<Vector2Int, RoomNode>();
        private readonly Vector2Int[] _dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        private List<GodAspect> _remainingGods = new List<GodAspect>();

        public IReadOnlyDictionary<Vector2Int, RoomNode> Grid => _grid;
        public Vector2Int CurrentPlayerGridPos { get; private set; }
        public int ActiveRunSeed { get; private set; }

        public event Action OnFloorGenerated;
        public event Action OnMapUpdated;

        private void Awake()
        {
            if (_remainingGods.Count == 0) ResetGodRotation();
        }

        private void Start()
        {
            if (_grid.Count == 0)
            {
                GenerateFloor(currentFloor);
            }
        }

        public void SetCustomSeed(string rawSeed)
        {
            if (string.IsNullOrWhiteSpace(rawSeed))
            {
                seed = 0;
                return;
            }

            string trimmed = rawSeed.Trim().Replace("COSM-", "");
            if (int.TryParse(trimmed, out int numeric))
            {
                seed = Mathf.Abs(numeric);
                return;
            }

            int hash = 17;
            for (int i = 0; i < trimmed.Length; i++)
            {
                hash = hash * 31 + trimmed[i];
            }
            seed = Mathf.Abs(hash) % 900000 + 100000;
        }

        public void ResetGodRotation()
        {
            SkippedRelicRooms = 0;
            ActiveRunSeed = seed != 0 ? seed : UnityEngine.Random.Range(100000, 999999);
            _remainingGods = new List<GodAspect>
            {
                GodAspect.Life,
                GodAspect.Death,
                GodAspect.Elements,
                GodAspect.Fate,
                GodAspect.Dreams
            };
        }

        public void AdvanceToNextFloor()
        {
            bool skippedRelic = _grid.Values.Any(r => r.type == RoomType.Relic && !r.visited);
            if (skippedRelic)
            {
                SkippedRelicRooms++;
            }

            currentFloor++;
            GenerateFloor(currentFloor);
        }

        public void GenerateFloor(int floorNumber)
        {
            ClearFloor();
            currentFloor = floorNumber;
            if (ActiveRunSeed == 0)
            {
                ActiveRunSeed = seed != 0 ? seed : UnityEngine.Random.Range(100000, 999999);
            }
            UnityEngine.Random.InitState(ActiveRunSeed + floorNumber * 7919);

            if (floorNumber % 2 == 1)
            {
                if (_remainingGods.Count == 0) ResetGodRotation();
                int idx = UnityEngine.Random.Range(0, _remainingGods.Count);
                activeGodTheme = _remainingGods[idx];
                _remainingGods.RemoveAt(idx);
            }

            float sizeMultiplier = (floorNumber % 2 == 0) ? 1.35f : 1.0f;
            if (FloorCurseManager.Instance != null)
            {
                FloorCurseManager.Instance.RollCurseForFloor(floorNumber);
                if (FloorCurseManager.IsLabyrinthCurseActive)
                {
                    sizeMultiplier *= 1.45f;
                }
            }
            int targetMainRooms = Mathf.RoundToInt(baseFloor1RoomCount * sizeMultiplier);

            Vector2Int center = new Vector2Int(gridSize / 2, gridSize / 2);
            CurrentPlayerGridPos = center;

            RoomNode startNode = new RoomNode
            {
                gridPos = center,
                type = RoomType.Start,
                distanceFromStart = 0,
                visited = true,
                revealed = true
            };
            _grid.Add(center, startNode);

            Queue<Vector2Int> frontier = new Queue<Vector2Int>();
            frontier.Enqueue(center);

            int safetyCounter = 0;
            while (_grid.Count < targetMainRooms && safetyCounter < 500)
            {
                safetyCounter++;
                if (frontier.Count == 0) frontier.Enqueue(center);

                Vector2Int current = frontier.Dequeue();
                foreach (Vector2Int dir in _dirs.OrderBy(_ => UnityEngine.Random.value))
                {
                    if (_grid.Count >= targetMainRooms) break;

                    Vector2Int next = current + dir;
                    if (!IsInBounds(next) || _grid.ContainsKey(next)) continue;
                    if (CountNeighbors(next) > 1) continue;
                    if (UnityEngine.Random.value < 0.4f) continue;

                    RoomNode node = new RoomNode
                    {
                        gridPos = next,
                        type = RoomType.Standard,
                        distanceFromStart = _grid[current].distanceFromStart + 1
                    };
                    _grid.Add(next, node);
                    frontier.Enqueue(next);
                }
            }

            int minDeadEnds = FloorCurseManager.IsLabyrinthCurseActive ? 7 : (floorNumber >= 2 ? 6 : 5);
            if (floorNumber % 2 == 0) minDeadEnds++;
            EnsureMinimumDeadEnds(minDeadEnds);
            LinkAllNeighbors();
            AssignSpecialRooms();
            PlaceSecretRooms(2);
            Spawn2DFloor();

            MarkRoomVisited(center);
            OnFloorGenerated?.Invoke();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && player.TryGetComponent(out SiblingInventory inv))
            {
                if (inv.HasFullMapReveal)
                {
                    RevealEntireFloorMap();
                }
                else if (inv.HasSecretRoomSense)
                {
                    RevealSecretRooms();
                }
            }
        }

        public void RevealSecretRooms()
        {
            foreach (RoomNode node in _grid.Values)
            {
                if (node.type == RoomType.Secret)
                {
                    node.revealed = true;
                }
            }
            OnMapUpdated?.Invoke();
        }

        public void RevealEntireFloorMap()
        {
            foreach (RoomNode node in _grid.Values)
            {
                node.revealed = true;
            }
            OnMapUpdated?.Invoke();
        }

        public void MarkRoomVisited(Vector2Int pos)
        {
            if (!_grid.TryGetValue(pos, out RoomNode node)) return;

            CurrentPlayerGridPos = pos;
            node.visited = true;
            node.revealed = true;

            for (int i = 0; i < node.neighbors.Count; i++)
            {
                if (_grid.TryGetValue(node.neighbors[i], out RoomNode neighbor) && neighbor.type != RoomType.Secret)
                {
                    neighbor.revealed = true;
                }
            }

            OnMapUpdated?.Invoke();
        }

        public void RevealRoom(Vector2Int pos)
        {
            if (!_grid.TryGetValue(pos, out RoomNode node)) return;
            node.revealed = true;
            OnMapUpdated?.Invoke();
        }

        private void EnsureMinimumDeadEnds(int minDeadEnds)
        {
            int attempts = 0;
            while (GetStandardDeadEnds().Count < minDeadEnds && attempts < 100)
            {
                attempts++;
                List<RoomNode> candidates = _grid.Values
                    .Where(r => r.type == RoomType.Standard)
                    .OrderBy(_ => UnityEngine.Random.value)
                    .ToList();

                foreach (RoomNode node in candidates)
                {
                    foreach (Vector2Int dir in _dirs.OrderBy(_ => UnityEngine.Random.value))
                    {
                        Vector2Int spurPos = node.gridPos + dir;
                        if (IsInBounds(spurPos) && !_grid.ContainsKey(spurPos) && CountNeighbors(spurPos) == 1)
                        {
                            _grid.Add(spurPos, new RoomNode
                            {
                                gridPos = spurPos,
                                type = RoomType.Standard,
                                distanceFromStart = node.distanceFromStart + 1
                            });
                            break;
                        }
                    }
                    if (GetStandardDeadEnds().Count >= minDeadEnds) break;
                }
            }
        }

        private void AssignSpecialRooms()
        {
            List<RoomNode> deadEnds = GetStandardDeadEnds()
                .OrderByDescending(r => r.distanceFromStart)
                .ToList();

            if (deadEnds.Count > 0)
            {
                deadEnds[0].type = RoomType.Boss;
                deadEnds.RemoveAt(0);
            }

            RoomType[] deadEndRoles = FloorCurseManager.IsLabyrinthCurseActive
                ? new[] { RoomType.Relic, RoomType.Relic, RoomType.Shop, RoomType.Prayer }
                : new[] { RoomType.Relic, RoomType.Shop, RoomType.Prayer };
            foreach (RoomType role in deadEndRoles)
            {
                if (deadEnds.Count == 0) break;
                int pick = UnityEngine.Random.Range(0, deadEnds.Count);
                deadEnds[pick].type = role;
                deadEnds.RemoveAt(pick);
            }

            if (currentFloor >= 2 && deadEnds.Count > 0)
            {
                float sanctumChance = Mathf.Clamp(0.22f + SkippedRelicRooms * 0.22f, 0.22f, 0.85f);
                if (UnityEngine.Random.value <= sanctumChance)
                {
                    int pick = UnityEngine.Random.Range(0, deadEnds.Count);
                    deadEnds[pick].type = RoomType.Sanctum;
                    deadEnds.RemoveAt(pick);
                    SkippedRelicRooms = 0;
                }
            }

            if (deadEnds.Count > 0 && UnityEngine.Random.value <= 0.65f)
            {
                int pick = UnityEngine.Random.Range(0, deadEnds.Count);
                deadEnds[pick].type = RoomType.Curse;
                deadEnds.RemoveAt(pick);
            }

            if (currentFloor % 2 == 0 && deadEnds.Count > 0)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null && player.TryGetComponent(out RunCurrencyWallet wallet) && wallet.cosmicDust >= 5)
                {
                    int pick = UnityEngine.Random.Range(0, deadEnds.Count);
                    deadEnds[pick].type = RoomType.Arcade;
                    deadEnds.RemoveAt(pick);
                }
            }

            List<RoomNode> minibossCandidates = _grid.Values
                .Where(r => r.type == RoomType.Standard && r.distanceFromStart >= 2)
                .OrderBy(_ => UnityEngine.Random.value)
                .ToList();

            for (int i = 0; i < Mathf.Min(2, minibossCandidates.Count); i++)
            {
                minibossCandidates[i].type = RoomType.Miniboss;
            }
        }

        private void PlaceSecretRooms(int count)
        {
            List<Vector2Int> idealSlots = new List<Vector2Int>();
            List<Vector2Int> fallbackSlots = new List<Vector2Int>();

            for (int x = 1; x < gridSize - 1; x++)
            {
                for (int y = 1; y < gridSize - 1; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (_grid.ContainsKey(pos)) continue;

                    int adjNonSecret = 0;
                    bool touchesBoss = false;

                    foreach (Vector2Int dir in _dirs)
                    {
                        if (_grid.TryGetValue(pos + dir, out RoomNode adj))
                        {
                            if (adj.type == RoomType.Boss) touchesBoss = true;
                            if (adj.type != RoomType.Secret) adjNonSecret++;
                        }
                    }

                    if (touchesBoss) continue;
                    if (adjNonSecret >= 2) idealSlots.Add(pos);
                    else if (adjNonSecret == 1) fallbackSlots.Add(pos);
                }
            }

            idealSlots = idealSlots.OrderBy(_ => UnityEngine.Random.value).ToList();
            fallbackSlots = fallbackSlots.OrderBy(_ => UnityEngine.Random.value).ToList();

            List<Vector2Int> combined = idealSlots.Concat(fallbackSlots).ToList();
            for (int i = 0; i < Mathf.Min(count, combined.Count); i++)
            {
                _grid.Add(combined[i], new RoomNode { gridPos = combined[i], type = RoomType.Secret });
            }
        }

        private void Spawn2DFloor()
        {
            GodThemePrefabs theme = godThemes.Find(t => t.god == activeGodTheme);
            if (theme == null && godThemes.Count > 0) theme = godThemes[0];

            Vector2Int center = new Vector2Int(gridSize / 2, gridSize / 2);

            foreach (RoomNode node in _grid.Values)
            {
                Vector3 worldPos = new Vector3(
                    (node.gridPos.x - center.x) * roomSpacing,
                    (node.gridPos.y - center.y) * roomSpacing,
                    0f
                );

                GameObject prefab = GetPrefabForNode(theme, node.type);
                if (prefab != null)
                {
                    node.instance = Instantiate(prefab, worldPos, Quaternion.identity, transform);
                    node.instance.name = $"Floor{currentFloor}_{activeGodTheme}_{node.type}_{node.gridPos.x}_{node.gridPos.y}";

                    if (node.instance.TryGetComponent(out SpriteRenderer floorSr))
                    {
                        floorSr.color = GetThemeFloorTint(activeGodTheme);
                    }

                    if (node.instance.TryGetComponent(out IslandCombatController2D combat))
                    {
                        combat.roomType = node.type;
                        combat.gridPos = node.gridPos;
                        combat.isStartingRoom = node.type == RoomType.Start;
                    }

                    if (node.type == RoomType.Shop && node.instance.TryGetComponent(out ShopForgeController shop))
                    {
                        shop.ConfigureForFloor(currentFloor);
                    }
                }
            }

            // 1. Spawn Bridges (including hidden bridges to Secret Rooms)
            Dictionary<(Vector2Int, Vector2Int), GameObject> spawnedBridges = new Dictionary<(Vector2Int, Vector2Int), GameObject>();
            foreach (RoomNode node in _grid.Values)
            {
                if (node.instance == null) continue;

                Vector3 originWorld = node.instance.transform.position;
                TryCreateDirectionalBridge(node, Vector2Int.up, originWorld, spawnedBridges);
                TryCreateDirectionalBridge(node, Vector2Int.right, originWorld, spawnedBridges);
            }

            // 2. Configure Isaac-style Room Walls, Key Locks & Secret Walls on all 4 edges
            foreach (RoomNode node in _grid.Values)
            {
                if (node.instance == null || !node.instance.TryGetComponent(out RoomDoorways2D doorways)) continue;

                foreach (Vector2Int dir in _dirs)
                {
                    Vector2Int neighborPos = node.gridPos + dir;
                    bool hasNeighbor = _grid.TryGetValue(neighborPos, out RoomNode neighbor);

                    if (!hasNeighbor)
                    {
                        doorways.ConfigureEdge(dir, false, false, false);
                        continue;
                    }

                    // Secret room's own inner doorway stays open behind the adjacent room's secret wall
                    if (node.type == RoomType.Secret)
                    {
                        bool openFromSecret = neighbor.type != RoomType.Boss && neighbor.type != RoomType.Secret;
                        doorways.ConfigureEdge(dir, openFromSecret, false, false);
                        continue;
                    }

                    bool isSecretNeighbor = neighbor.type == RoomType.Secret;
                    if (isSecretNeighbor && node.type == RoomType.Boss)
                    {
                        doorways.ConfigureEdge(dir, false, false, false);
                        continue;
                    }

                    spawnedBridges.TryGetValue((node.gridPos, neighborPos), out GameObject bridgeObj);
                    bool requiresKey = neighbor.type == RoomType.Relic && currentFloor >= 2;
                    bool isCurseDoor = node.type == RoomType.Curse;
                    doorways.ConfigureEdge(dir, true, isSecretNeighbor, requiresKey, bridgeObj, neighborPos, isCurseDoor);
                }
            }
        }

        private void TryCreateDirectionalBridge(
            RoomNode origin,
            Vector2Int dir,
            Vector3 originWorld,
            Dictionary<(Vector2Int, Vector2Int), GameObject> bridgeLookup)
        {
            Vector2Int targetPos = origin.gridPos + dir;
            if (!_grid.TryGetValue(targetPos, out RoomNode target) || lightBridgePrefab == null || target.instance == null) return;
            if (origin.type == RoomType.Secret && target.type == RoomType.Secret) return;
            if ((origin.type == RoomType.Boss && target.type == RoomType.Secret)
                || (origin.type == RoomType.Secret && target.type == RoomType.Boss)) return;

            Vector3 bridgePos = originWorld + new Vector3(dir.x, dir.y, 0f) * (roomSpacing * 0.5f);
            Quaternion bridgeRot = (dir == Vector2Int.right) ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.identity;

            GameObject bridge = Instantiate(lightBridgePrefab, bridgePos, bridgeRot, transform);
            bridge.name = $"LightBridge_{origin.gridPos}_to_{targetPos}";
            bridgeLookup[(origin.gridPos, targetPos)] = bridge;
            bridgeLookup[(targetPos, origin.gridPos)] = bridge;

            bool touchesSecret = origin.type == RoomType.Secret || target.type == RoomType.Secret;
            if (touchesSecret)
            {
                bridge.SetActive(false);
                return;
            }

            if (origin.instance.TryGetComponent(out IslandCombatController2D originCombat))
                originCombat.RegisterBridge(bridge);

            if (target.instance.TryGetComponent(out IslandCombatController2D targetCombat))
                targetCombat.RegisterBridge(bridge);
        }

        private static Color GetThemeFloorTint(GodAspect god)
        {
            switch (god)
            {
                case GodAspect.Life: return new Color(1f, 0.84f, 0.82f, 1f);
                case GodAspect.Death: return new Color(0.84f, 0.88f, 1f, 1f);
                case GodAspect.Elements: return new Color(0.84f, 1f, 0.88f, 1f);
                case GodAspect.Fate: return new Color(1f, 0.94f, 0.78f, 1f);
                case GodAspect.Dreams: return new Color(0.94f, 0.82f, 1f, 1f);
                default: return Color.white;
            }
        }

        private GameObject GetPrefabForNode(GodThemePrefabs theme, RoomType type)
        {
            if (theme == null) return null;

            switch (type)
            {
                case RoomType.Start: return theme.startRoomPrefab;
                case RoomType.Miniboss: return theme.minibossRoomPrefab;
                case RoomType.Relic: return theme.relicRoomPrefab;
                case RoomType.Shop: return theme.shopRoomPrefab;
                case RoomType.Prayer: return theme.prayerRoomPrefab;
                case RoomType.Boss: return theme.bossRoomPrefab;
                case RoomType.Secret: return theme.secretRoomPrefab;
                case RoomType.Sanctum: return theme.sanctumRoomPrefab;
                case RoomType.Curse: return theme.curseRoomPrefab;
                case RoomType.Arcade: return theme.arcadeRoomPrefab;
                default:
                    return (theme.standardRoomPrefabs != null && theme.standardRoomPrefabs.Length > 0)
                        ? theme.standardRoomPrefabs[UnityEngine.Random.Range(0, theme.standardRoomPrefabs.Length)]
                        : null;
            }
        }

        private List<RoomNode> GetStandardDeadEnds()
        {
            return _grid.Values
                .Where(r => r.type == RoomType.Standard && CountNeighbors(r.gridPos) == 1)
                .ToList();
        }

        private void LinkAllNeighbors()
        {
            foreach (RoomNode node in _grid.Values)
            {
                node.neighbors.Clear();
                foreach (Vector2Int dir in _dirs)
                {
                    if (_grid.ContainsKey(node.gridPos + dir))
                    {
                        node.neighbors.Add(node.gridPos + dir);
                    }
                }
            }
        }

        private int CountNeighbors(Vector2Int pos) => _dirs.Count(d => _grid.ContainsKey(pos + d));
        private bool IsInBounds(Vector2Int pos) => pos.x >= 0 && pos.x < gridSize && pos.y >= 0 && pos.y < gridSize;

        private void ClearFloor()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
            _grid.Clear();
        }
    }
}
