using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// 2D 타일맵 기반 A* 경로 탐색 시스템
public class Pathfinding : MonoBehaviour
{
    public static Pathfinding Instance;
    public Tilemap tilemap;                  // 사용할 타일맵 (이동 가능 여부 확인에 사용)
    public bool showDebugGizmos = false;     // 디버그용 타일 색상 표시 여부

    private void Awake()
    {
        Instance = this;
    }

    /// 시작 위치부터 목표 위치까지의 경로를 찾는다
    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 goalWorldPos)
    {
        // Z축 제거 (2D 평면)
        Vector3Int start = tilemap.WorldToCell(new Vector3(startWorldPos.x, startWorldPos.y, 0));
        Vector3Int goal = tilemap.WorldToCell(new Vector3(goalWorldPos.x, goalWorldPos.y, 0));

        //Debug.Log($"[A*] 요청: start={start} / goal={goal}");

        // 시작 지점에 타일이 없으면 경로 못 찾음
        if (!tilemap.HasTile(start))
        {
            //Debug.LogWarning($"[A*] 시작 타일 없음: {start}");
            return null;
        }

        // 목표 지점이 장애물일 경우: 근처의 가장 가까운 이동 가능한 셀로 변경
        if (!IsWalkable(goal))
        {
            //Debug.LogWarning($"[A*] 도착 셀에 장애물 존재: {goal}");
            goal = GetNearestWalkable(goal, startWorldPos);
            if (!tilemap.HasTile(goal))
            {
                //Debug.LogWarning("[A*] 주변에도 유효한 목표 없음");
                return null;
            }
        }

        // A* 탐색 초기화
        var closedSet = new HashSet<Vector3Int>();                 // 이미 방문한 셀
        var openSet = new PriorityQueue<PathNode>();               // 방문 예정인 셀
        var cameFrom = new Dictionary<Vector3Int, Vector3Int>();   // 이동 경로 저장용
        var gScore = new Dictionary<Vector3Int, float>();          // 실제 비용

        openSet.Enqueue(new PathNode(start, 0));
        gScore[start] = 0;

        int loopLimit = 10000;
        int loopCount = 0;

        while (openSet.Count > 0)
        {
            if (++loopCount > loopLimit)
            {
                Debug.LogWarning("[A*] 경로 탐색 실패 또는 루프 초과");
                return null;
            }

            PathNode current = openSet.Dequeue();

            // 목표에 도착했다면 경로 되짚어서 반환
            if (current.position == goal)
                return ReconstructPath(cameFrom, current.position);

            closedSet.Add(current.position);

            // 이웃 셀 탐색
            foreach (var neighbor in GetNeighbors(current.position))
            {
                if (closedSet.Contains(neighbor) || !IsWalkable(neighbor)) continue;

                float tentativeG = gScore[current.position] + 1; // 셀 간 이동 비용 1

                if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
                {
                    cameFrom[neighbor] = current.position;
                    gScore[neighbor] = tentativeG;

                    float fScore = tentativeG + GetEstimatedCost(neighbor, goal); // A* = g + h
                    openSet.Enqueue(new PathNode(neighbor, fScore));
                }
            }
        }

        Debug.LogWarning("[A*] 경로 없음");
        return null;
    }

    /// 상하좌우 4방향 이웃 셀 반환
    private List<Vector3Int> GetNeighbors(Vector3Int pos)
    {
        return new List<Vector3Int>
        {
            pos + Vector3Int.up,
            pos + Vector3Int.down,
            pos + Vector3Int.left,
            pos + Vector3Int.right
        };
    }

    /// 목표까지의 예상 거리 계산 (가로 + 세로 거리)
    private float GetEstimatedCost(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    /// 목표 셀까지 이동한 경로를 되짚어서 경로 리스트로 반환
    private List<Vector3> ReconstructPath(Dictionary<Vector3Int, Vector3Int> cameFrom, Vector3Int current)
    {
        var path = new List<Vector3> { tilemap.GetCellCenterWorld(current) };

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, tilemap.GetCellCenterWorld(current));
        }

        return path;
    }

    /// 해당 셀이 실제로 이동 가능한지 판단 (타일이 있고, 콜라이더가 없음)
    private bool IsWalkable(Vector3Int cellPos)
    {
        if (!tilemap.HasTile(cellPos)) return false;

        Vector3 world = tilemap.GetCellCenterWorld(cellPos);
        Collider2D hit = Physics2D.OverlapCircle(world, 0.15f);

        return hit == null || hit.CompareTag("Player"); // 콜라이더가 없거나, Player는 무시
    }

    /// 장애물일 경우: 주변에 있는 가장 가까운 이동 가능한 셀 반환
    private Vector3Int GetNearestWalkable(Vector3Int goal, Vector3 playerWorldPos)
    {
        var directions = new Vector3Int[]
        {
            Vector3Int.up,
            Vector3Int.down,
            Vector3Int.left,
            Vector3Int.right
        };

        Vector3Int best = goal;
        float bestDist = float.MaxValue;

        foreach (var dir in directions)
        {
            Vector3Int neighbor = goal + dir;
            if (!tilemap.HasTile(neighbor) || !IsWalkable(neighbor)) continue;

            float dist = Vector3.Distance(tilemap.GetCellCenterWorld(neighbor), playerWorldPos);
            if (dist < bestDist)
            {
                best = neighbor;
                bestDist = dist;
            }
        }

        return best;
    }

#if UNITY_EDITOR
    /// 디버그용: 이동 가능 타일은 초록색, 장애물은 빨간색으로 표시
    private void OnDrawGizmos()
    {
        if (!showDebugGizmos || tilemap == null) return;

        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(pos)) continue;

            Vector3 center = tilemap.GetCellCenterWorld(pos);
            Gizmos.color = IsWalkable(pos) ? new Color(0, 1, 0, 0.3f) : new Color(1, 0, 0, 0.3f);
            Gizmos.DrawCube(center, Vector3.one * 0.9f);
        }
    }
#endif

    /// 경로 탐색용 노드 클래스 (위치 + 비용)
    private class PathNode : System.IComparable<PathNode>
    {
        public Vector3Int position;
        public float cost;

        public PathNode(Vector3Int pos, float c)
        {
            position = pos;
            cost = c;
        }

        public int CompareTo(PathNode other)
        {
            return cost.CompareTo(other.cost);
        }
    }
}
