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
        Vector3Int start = tilemap.WorldToCell(new Vector3(startWorldPos.x, startWorldPos.y, 0));
        Vector3Int goal = tilemap.WorldToCell(new Vector3(goalWorldPos.x, goalWorldPos.y, 0));

        //Debug.Log($"[A*] 요청: start={start} / goal={goal}");

        // 시작 지점에 타일이 없으면 경로 못 찾음
        if (!tilemap.HasTile(start))
        {
            Debug.LogWarning($"[A*] 시작 타일 없음: {start}");
            return null;
        }

        // 자동 분기 처리
        if (IsObstacle(goal))
        {
            // 1: 목표 오브젝트가 포함된 장애물 셀 그룹 탐색
            HashSet<Vector3Int> obstacleGroup = GetObstacleGroup(goal);

            // 2: 외곽 후보 타일 찾기
            List<Vector3Int> outerCells = GetOuterAdjacentCells(obstacleGroup);

            if (outerCells.Count == 0)
            {
                Debug.LogWarning("[A*] 외곽 이동 가능 셀 없음");
                return null;
            }

            // 3: 캐릭터 기준 가장 가까운 외곽 셀 Goal로 설정
            goal = GetNearestGoalCell(outerCells, goalWorldPos, startWorldPos);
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

        // Debug.LogWarning("[A*] 경로 없음");
        return null;
    }

    private HashSet<Vector3Int> GetObstacleGroup(Vector3Int startCell)
    {
        HashSet<Vector3Int> obstacleGroup = new();
        Queue<Vector3Int> toVisit = new();
        toVisit.Enqueue(startCell);

        while (toVisit.Count > 0)
        {
            Vector3Int current = toVisit.Dequeue();

            if (obstacleGroup.Contains(current)) continue;
            if (!tilemap.HasTile(current)) continue;

            Vector3 worldPos = tilemap.GetCellCenterWorld(current);
            Collider2D hit = Physics2D.OverlapCircle(worldPos, 0.15f);

            if (hit != null && !hit.isTrigger && !hit.CompareTag("Player"))
            {
                obstacleGroup.Add(current);

                // 상하좌우 연결된 셀들만 검사 (대각선 X)
                var neighbors = new Vector3Int[]
                {
                current + Vector3Int.up,
                current + Vector3Int.down,
                current + Vector3Int.left,
                current + Vector3Int.right
                };

                foreach (var neighbor in neighbors)
                {
                    if (!obstacleGroup.Contains(neighbor))
                        toVisit.Enqueue(neighbor);
                }
            }
        }

        return obstacleGroup;
    }

    private List<Vector3Int> GetOuterAdjacentCells(HashSet<Vector3Int> obstacleGroup)
    {
        List<Vector3Int> outerCells = new();

        foreach (var cell in obstacleGroup)
        {
            var neighbors = new Vector3Int[]
            {
            cell + Vector3Int.up,
            cell + Vector3Int.down,
            cell + Vector3Int.left,
            cell + Vector3Int.right
            };

            foreach (var neighbor in neighbors)
            {
                if (obstacleGroup.Contains(neighbor)) continue;  // 장애물 그룹 내부는 제외
                if (!tilemap.HasTile(neighbor)) continue;
                if (!IsWalkable(neighbor)) continue;

                if (!outerCells.Contains(neighbor))
                    outerCells.Add(neighbor);
            }
        }

        return outerCells;
    }

    /// 장애물일 경우: 주변에 있는 가장 가까운 이동 가능한 셀 반환
    private Vector3Int GetNearestGoalCell(List<Vector3Int> candidates, Vector3 goalWorldPos, Vector3 characterWorldPos)
    {
        Vector3Int bestCell = candidates[0];
        float bestScore = float.MaxValue;

        float goalWeight = 0.7f;
        float characterWeight = 0.3f;

        foreach (var cell in candidates)
        {
            Vector3 cellCenter = tilemap.GetCellCenterWorld(cell);

            // 1. 목표 오브젝트와의 거리를 계산
            float distToGoal = Vector3.Distance(cellCenter, goalWorldPos);

            // 2. 캐릭터와의 거리를 계산
            float distToCharacter = Vector3.Distance(cellCenter, characterWorldPos);

            // 3. 두 거리에 가중치를 곱해 최종 점수를 계산
            float score = (distToGoal * goalWeight) + (distToCharacter * characterWeight);

            if (score < bestScore)
            {
                bestScore = score;
                bestCell = cell;
            }
        }

        return bestCell;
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

    // 해당 셀이 실제로 이동 가능한지 판단 
    // (타일이 있고, 콜라이더가 있으나 isTrigger가 켜져있음)
    private bool IsWalkable(Vector3Int cellPos)
    {
        if (!tilemap.HasTile(cellPos)) return false;

        Vector3 world = tilemap.GetCellCenterWorld(cellPos);
        Collider2D[] hits = Physics2D.OverlapCircleAll(world, 0.15f);

        // 콜라이더가 없는 경우 이동 가능
        if (hits.Length == 0) return true;

        // 모든 콜라이더를 검사하여 하나라도 isTrigger가 false인 콜라이더가 있으면 이동 불가능
        foreach (var hit in hits)
        {
            // Player 태그는 항상 통과 가능
            if (hit.CompareTag("Player")) continue;

            if (!hit.isTrigger) return false;
        }

        // 모든 콜라이더가 isTrigger이거나 Player 태그일 경우 이동 가능
        return true;
    }

    private bool IsObstacle(Vector3Int cellPos)
    {
        if (!tilemap.HasTile(cellPos)) return false;

        Vector3 world = tilemap.GetCellCenterWorld(cellPos);
        Collider2D[] hits = Physics2D.OverlapCircleAll(world, 0.15f);

        // hits가 없으면 장애물 아님
        if (hits.Length == 0) return false;

        // 모든 콜라이더를 검사하여 하나라도 isTrigger가 false인 장애물 콜라이더가 있는지 확인
        foreach (var hit in hits)
        {
            if (!hit.isTrigger && !hit.CompareTag("Player")) return true;
        }

        // 하나도 없으면 장애물 아님
        return false;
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
