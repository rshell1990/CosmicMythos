using System;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Configures a room's 4 cardinal edges (North, South, East, West) so non-connected edges
    /// stay sealed with solid walls, normal connections open doorways, Relic rooms can be Key-locked,
    /// and Secret Room connections hide behind a Shatter Spark-breakable SecretWallBarrier2D.
    /// </summary>
    public class RoomDoorways2D : MonoBehaviour
    {
        [Serializable]
        public class CardinalEdge
        {
            public GameObject solidWall;
            public GameObject combatBarrier;
            public SecretWallBarrier2D secretWall;
            public KeyLockedDoor2D keyLockDoor;
            public GameObject curseThornDoor;
            [HideInInspector] public bool hasOpenConnection;
        }

        public CardinalEdge north = new CardinalEdge();
        public CardinalEdge south = new CardinalEdge();
        public CardinalEdge east = new CardinalEdge();
        public CardinalEdge west = new CardinalEdge();

        public void ConfigureEdge(
            Vector2Int dir,
            bool hasNeighbor,
            bool isSecretNeighbor,
            bool requiresAstralKey,
            GameObject hiddenSecretBridge = null,
            Vector2Int secretGridPos = default,
            bool isCurseDoor = false)
        {
            CardinalEdge edge = GetEdge(dir);
            if (edge == null) return;

            edge.hasOpenConnection = hasNeighbor && !isSecretNeighbor;

            if (!hasNeighbor)
            {
                if (edge.solidWall != null) edge.solidWall.SetActive(true);
                if (edge.combatBarrier != null) edge.combatBarrier.SetActive(false);
                if (edge.secretWall != null) edge.secretWall.gameObject.SetActive(false);
                if (edge.keyLockDoor != null) edge.keyLockDoor.gameObject.SetActive(false);
                if (edge.curseThornDoor != null) edge.curseThornDoor.SetActive(false);
                return;
            }

            if (isSecretNeighbor)
            {
                if (edge.solidWall != null) edge.solidWall.SetActive(edge.secretWall == null);
                if (edge.combatBarrier != null) edge.combatBarrier.SetActive(false);
                if (edge.keyLockDoor != null) edge.keyLockDoor.gameObject.SetActive(false);
                if (edge.curseThornDoor != null) edge.curseThornDoor.SetActive(false);
                if (edge.secretWall != null)
                {
                    edge.secretWall.gameObject.SetActive(true);
                    edge.secretWall.hiddenLightBridge = hiddenSecretBridge;
                    edge.secretWall.linkedSecretGridPos = secretGridPos;
                }
                return;
            }

            // Standard open doorway
            if (edge.solidWall != null) edge.solidWall.SetActive(false);
            if (edge.secretWall != null) edge.secretWall.gameObject.SetActive(false);

            if (edge.keyLockDoor != null)
            {
                edge.keyLockDoor.gameObject.SetActive(requiresAstralKey);
            }

            if (edge.curseThornDoor != null)
            {
                edge.curseThornDoor.SetActive(isCurseDoor);
            }
        }

        public void SetCombatLockdown(bool locked)
        {
            SetEdgeCombatBarrier(north, locked);
            SetEdgeCombatBarrier(south, locked);
            SetEdgeCombatBarrier(east, locked);
            SetEdgeCombatBarrier(west, locked);
        }

        private static void SetEdgeCombatBarrier(CardinalEdge edge, bool locked)
        {
            if (edge?.combatBarrier == null) return;
            edge.combatBarrier.SetActive(locked && edge.hasOpenConnection);
        }

        private CardinalEdge GetEdge(Vector2Int dir)
        {
            if (dir == Vector2Int.up) return north;
            if (dir == Vector2Int.down) return south;
            if (dir == Vector2Int.right) return east;
            if (dir == Vector2Int.left) return west;
            return null;
        }
    }
}
