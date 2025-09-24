using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 2D 타일맵 환경에서 A* 알고리즘을 사용하여 경로를 탐색하는 시스템
/// </summary>
public class Pathfinding : MonoBehaviour
{
    // ============== Singleton & Public Fields ==============
    public static Pathfinding Instance;
    private ZoneManager zoneManager;

    // ================== Debugging Tools ==================
    public bool showDebugGizmos = false;
    [HideInInspector] public Dictionary<Vector3Int, Color> debugPathCells = new();

    // ===================================================================
    //                         Unity Methods
    // ===================================================================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ===================================================================
    //                         Public Methods
    // ===================================================================

    /// <summary>
    /// 지정된 시작 위치에서 목표 위치까지의 경로 찾기
    /// </summary>
    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 goalWorldPos, CharacterController character = null)
    {
        if (zoneManager == null)
        {
            zoneManager = ZoneManager.Instance;
        }

        // 월드 좌표를 타일맵의 셀 좌표로 변환
        Vector3Int startCell = zoneManager.baseTilemap.WorldToCell(startWorldPos);
        Vector3Int goalCell = zoneManager.baseTilemap.WorldToCell(goalWorldPos);

        string debugPrefix = character != null ? $"[A*] ({character.gameObject.name}) " : "[A*] ";

        if (!zoneManager.HasTile(startCell))
        {
            Debug.LogWarning($"[A*] 시작 타일({startCell})을 찾을 수 없습니다.");
            return null;
        }

        // 1. 목표 지점이 장애물인지 확인
        if (IsObstacle(goalCell))
        {
            // 2. 연결된 장애물 그룹 전체를 찾음
            HashSet<Vector3Int> obstacleGroup = GetObstacleGroup(goalCell);

            // 3. 장애물 그룹을 둘러싼 이동 가능한 외곽 타일들을 찾음
            List<Vector3Int> outerCells = GetOuterAdjacentCells(obstacleGroup);

            if (outerCells.Count == 0)
            {
                Debug.LogWarning($"{debugPrefix} 외곽 이동 가능 셀 없음. 시작: {startCell}, 목표: {goalCell}");
                return null;
            }

            // 4. 외곽 타일 중 가장 적합한 곳을 새로운 목표 지점(goal)으로 설정
            goalCell = GetNearestGoalCell(outerCells, goalWorldPos, startWorldPos);
        }

        // 5. A* 알고리즘으로 최종 경로 탐색
        return AStarSearch(startCell, goalCell, debugPrefix);
    }


    // ===================================================================
    //                        A* Core Algorithm
    // ===================================================================

    /// <summary>
    /// A* 알고리즘의 핵심 로직을 수행
    /// </summary>
    private List<Vector3> AStarSearch(Vector3Int start, Vector3Int goal, string debugPrefix)
    {
        var openSet = new PriorityQueue<PathNode>();
        var cameFrom = new Dictionary<Vector3Int, Vector3Int>();
        var gScore = new Dictionary<Vector3Int, float>();
        var closedSet = new HashSet<Vector3Int>();

        gScore[start] = 0;
        openSet.Enqueue(new PathNode(start, GetEstimatedCost(start, goal)));

        int loopLimit = 10000;
        int loopCount = 0;

        while (openSet.Count > 0)
        {
            if (++loopCount > loopLimit)
            {
                Debug.LogWarning($"{debugPrefix} 경로 탐색이 너무 오래 걸려 중단합니다.");
                return null;
            }

            PathNode current = openSet.Dequeue();
            closedSet.Add(current.position);

            if (current.position == goal)
            {
                return ReconstructPath(cameFrom, current.position);
            }

            foreach (var neighbor in GetNeighbors(current.position))
            {
                if (closedSet.Contains(neighbor) || !IsWalkable(neighbor))
                {
                    continue;
                }

                float tentativeGScore = gScore.GetValueOrDefault(current.position, float.MaxValue) + 1;

                if (tentativeGScore < gScore.GetValueOrDefault(neighbor, float.MaxValue))
                {
                    cameFrom[neighbor] = current.position;
                    gScore[neighbor] = tentativeGScore;
                    float fScore = tentativeGScore + GetEstimatedCost(neighbor, goal);
                    openSet.Enqueue(new PathNode(neighbor, fScore));
                }
            }
        }

        return null; // 경로를 찾지 못함
    }

    /// <summary>
    /// 탐색이 완료된 경로를 역추적하여 월드 좌표 리스트로 만듦
    /// </summary>
    private List<Vector3> ReconstructPath(Dictionary<Vector3Int, Vector3Int> cameFrom, Vector3Int current)
    {
        var path = new List<Vector3> { zoneManager.baseTilemap.GetCellCenterWorld(current) }; // 추가부분
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, zoneManager.baseTilemap.GetCellCenterWorld(current)); // 추가부분
        }
        return path;
    }


    // ===================================================================
    //                  Obstacle & Tile Analysis Methods
    // ===================================================================

    /// <summary>
    /// 특정 셀이 이동 가능한지 판단 (A* 알고리즘의 경로 계산 시 사용)
    /// </summary>
    private bool IsWalkable(Vector3Int cellPos)
    {
        if (!zoneManager.HasTile(cellPos)) return false; // 추가부분

        Vector3 worldPos = zoneManager.baseTilemap.GetCellCenterWorld(cellPos); // 추가부분
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.15f);

        if (hits.Length == 0) return true;

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player")) continue;

            if (hit.gameObject.GetComponent<FarmController>() != null ||
                hit.gameObject.GetComponent<CropFieldController>() != null ||
                hit.gameObject.GetComponent<ConstructionFieldController>() != null)
            {
                continue;
            }

            if (!hit.isTrigger) return false;
        }

        return true;
    }

    /// <summary>
    /// 특정 셀이 상호작용이 불가능한 '장애물'인지 판단 (목표 지점 설정 시 사용)
    /// </summary>
    private bool IsObstacle(Vector3Int cellPos)
    {
        if (!zoneManager.HasTile(cellPos)) return false;

        Vector3 worldPos = zoneManager.baseTilemap.GetCellCenterWorld(cellPos);
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.15f);

        if (hits.Length == 0) return false;

        foreach (var hit in hits)
        {
            if (hit.gameObject.GetComponent<FarmController>() != null ||
                hit.gameObject.GetComponent<CropFieldController>() != null ||
                hit.gameObject.GetComponent<ConstructionFieldController>() != null)
            {
                continue;
            }

            if (!hit.isTrigger && !hit.CompareTag("Player")) return true;
        }

        return false;
    }

    /// <summary>
    /// 시작 셀로부터 연결된 모든 장애물 셀들의 그룹을 찾기
    /// </summary>
    private HashSet<Vector3Int> GetObstacleGroup(Vector3Int startCell)
    {
        var obstacleGroup = new HashSet<Vector3Int>();
        var toVisit = new Queue<Vector3Int>();
        var visited = new HashSet<Vector3Int>();

        toVisit.Enqueue(startCell);
        visited.Add(startCell);

        while (toVisit.Count > 0)
        {
            Vector3Int current = toVisit.Dequeue();

            if (IsObstacle(current))
            {
                obstacleGroup.Add(current);

                foreach (var neighbor in GetNeighbors(current))
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        toVisit.Enqueue(neighbor);
                    }
                }
            }
        }
        return obstacleGroup;
    }

    /// <summary>
    /// 장애물 그룹의 경계에 있는 이동 가능한 외곽 셀 들을 찾기
    /// </summary>
    private List<Vector3Int> GetOuterAdjacentCells(HashSet<Vector3Int> obstacleGroup)
    {
        var outerCells = new List<Vector3Int>();
        foreach (var cell in obstacleGroup)
        {
            foreach (var neighbor in GetNeighbors(cell))
            {
                if (!obstacleGroup.Contains(neighbor) && IsWalkable(neighbor) && !outerCells.Contains(neighbor))
                {
                    outerCells.Add(neighbor);
                }
            }
        }
        return outerCells;
    }

    /// <summary>
    /// 외곽 셀 후보들 중에서 가장 적합한 위치를 선택
    /// </summary>
    private Vector3Int GetNearestGoalCell(List<Vector3Int> candidates, Vector3 goalWorldPos, Vector3 characterWorldPos)
    {
        Vector3Int bestCell = candidates[0];
        float bestScore = float.MaxValue;

        const float goalWeight = 0.7f;
        const float characterWeight = 0.3f;

        foreach (var cell in candidates)
        {
            Vector3 cellCenter = zoneManager.baseTilemap.GetCellCenterWorld(cell); // 추가부분
            float distToGoal = Vector3.Distance(cellCenter, goalWorldPos);
            float distToCharacter = Vector3.Distance(cellCenter, characterWorldPos);
            float score = (distToGoal * goalWeight) + (distToCharacter * characterWeight);

            if (score < bestScore)
            {
                bestScore = score;
                bestCell = cell;
            }
        }
        return bestCell;
    }


    // ===================================================================
    //                      A* Helper Methods & Class
    // ===================================================================

    /// <summary>
    /// 현재 셀의 상하좌우 이웃 셀들을 반환
    /// </summary>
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

    /// <summary>
    /// 현재 위치에서 목표 위치까지의 예상 비용(Heuristic)을 계산
    /// </summary>
    private float GetEstimatedCost(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    /// <summary>
    /// A* 알고리즘의 OpenSet에서 사용할 우선순위 큐 노드
    /// </summary>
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

#if UNITY_EDITOR
    /// <summary>
    /// Scene 뷰에서 이동 가능/불가능 타일을 시각적으로 표시
    /// </summary>
    private void OnDrawGizmos()
    {
        if (!showDebugGizmos || zoneManager == null || zoneManager.baseTilemap == null) return;

        // 참고: 기즈모는 기준 타일맵의 경계 내에서만 그림
        foreach (var pos in zoneManager.baseTilemap.cellBounds.allPositionsWithin)
        {
            if (!zoneManager.HasTile(pos)) continue;

            Vector3 center = zoneManager.baseTilemap.GetCellCenterWorld(pos);
            Gizmos.color = IsWalkable(pos) ? new Color(0, 1, 0, 0.3f) : new Color(1, 0, 0, 0.3f);
            Gizmos.DrawCube(center, Vector3.one * 0.9f);
        }

        if (debugPathCells.Count > 0)
        {
            foreach (var entry in debugPathCells)
            {
                Vector3 cellCenter = zoneManager.baseTilemap.GetCellCenterWorld(entry.Key);
                Gizmos.color = entry.Value;
                Gizmos.DrawCube(cellCenter, Vector3.one * 0.95f);
            }
        }
    }
#endif
}