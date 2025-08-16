using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 2D 타일맵 환경에서 A* 알고리즘을 사용하여 경로를 탐색하는 시스템
/// 장애물이나 이동 불가 타일을 피해 최단 경로를 계산
/// </summary>
public class Pathfinding : MonoBehaviour
{
    // ============== Singleton & Public Fields ==============
    public static Pathfinding Instance;
    public Tilemap tilemap; // 경로 탐색의 기준이 되는 타일맵

    // ================== Debugging Tools ==================
    public bool showDebugGizmos = false; // true일 경우 Scene 뷰에 탐색 가능 영역과 경로를 시각적으로 표시
    [HideInInspector] public Dictionary<Vector3Int, Color> debugPathCells = new();


    // ===================================================================
    //                          Public Methods
    // ===================================================================

    /// <summary>
    /// 지정된 시작 위치에서 목표 위치까지의 경로를 찾습니다.
    /// </summary>
    /// <param name="startWorldPos">시작 월드 좌표</param>
    /// <param name="goalWorldPos">목표 월드 좌표</param>
    /// <param name="character">경로를 요청한 캐릭터(디버깅용)</param>
    /// <returns>경로를 찾았을 경우 Vector3 리스트, 찾지 못했을 경우 null</returns>
    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 goalWorldPos, CharacterController character = null)
    {
        // 월드 좌표를 타일맵의 셀 좌표로 변환
        Vector3Int startCell = tilemap.WorldToCell(startWorldPos);
        Vector3Int goalCell = tilemap.WorldToCell(goalWorldPos);

        string debugPrefix = character != null ? $"[A*] ({character.gameObject.name}) " : "[A*] ";

        if (!tilemap.HasTile(startCell))
        {
            Debug.LogWarning($"[A*] 시작 타일({startCell})을 찾을 수 없습니다.");
            return null;
        }

        // 1. 목표 지점이 장애물인지 확인
        if (IsObstacle(goalCell))
        {
            // 2. 장애물이라면, 연결된 장애물 그룹 전체를 찾음
            HashSet<Vector3Int> obstacleGroup = GetObstacleGroup(goalCell);

            // 3. 장애물 그룹을 둘러싼 이동 가능한 외곽 타일들을 찾음
            List<Vector3Int> outerCells = GetOuterAdjacentCells(obstacleGroup);

            if (outerCells.Count == 0)
            {
                Debug.LogWarning($"{debugPrefix} 외곽 이동 가능 셀 없음. 시작: {startCell}, 목표: {goalCell}");
                return null;
            }

            // 4. 외곽 타일 중 현재 위치와 가장 가까운 곳을 새로운 목표 지점(goal)으로 설정
            goalCell = GetNearestGoalCell(outerCells, goalWorldPos, startWorldPos);
        }

        // 5. A* 알고리즘으로 최종 경로 탐색
        return AStarSearch(startCell, goalCell, debugPrefix);
    }


    // ===================================================================
    //                        A* Core Algorithm
    // ===================================================================

    /// <summary>
    /// A* 알고리즘의 핵심 로직을 수행합니다.
    /// </summary>
    private List<Vector3> AStarSearch(Vector3Int start, Vector3Int goal, string debugPrefix)
    {
        // A* 탐색에 필요한 자료구조들
        var openSet = new PriorityQueue<PathNode>();      // 방문 예정인 노드 (비용이 가장 낮은 노드가 우선)
        var cameFrom = new Dictionary<Vector3Int, Vector3Int>(); // 어디에서 왔는지 경로를 추적

        var gScore = new Dictionary<Vector3Int, float>(); // 시작점부터 현재 노드까지의 실제 비용
        var closedSet = new HashSet<Vector3Int>();        // 이미 방문이 끝난 노드

        // 시작점 초기화
        gScore[start] = 0;
        openSet.Enqueue(new PathNode(start, GetEstimatedCost(start, goal))); // fScore = gScore(0) + hScore

        int loopLimit = 10000;
        int loopCount = 0;

        while (openSet.Count > 0)
        {
            if (++loopCount > loopLimit)
            {
                Debug.LogWarning($"{debugPrefix} 경로 탐색이 너무 오래 걸려 중단합니다. (무한루프 가능성)");
                return null;
            }

            PathNode current = openSet.Dequeue();
            closedSet.Add(current.position);

            // 목표에 도달했다면 경로를 역추적하여 반환
            if (current.position == goal)
            {
                return ReconstructPath(cameFrom, current.position);
            }

            // 현재 노드의 이웃들을 탐색
            foreach (var neighbor in GetNeighbors(current.position))
            {
                // 이미 방문했거나, 이동 불가능한 타일이면 건너뛰기
                if (closedSet.Contains(neighbor) || !IsWalkable(neighbor))
                {
                    continue;
                }

                // 시작점에서 이웃 노드까지의 새로운 gScore(실제 비용) 계산
                float tentativeGScore = gScore.GetValueOrDefault(current.position, float.MaxValue) + 1;

                // 더 저렴한 경로를 발견했을 경우
                if (tentativeGScore < gScore.GetValueOrDefault(neighbor, float.MaxValue))
                {
                    cameFrom[neighbor] = current.position;
                    gScore[neighbor] = tentativeGScore;

                    // fScore(총 예상 비용) = gScore(실제 비용) + hScore(예상 비용)
                    float fScore = tentativeGScore + GetEstimatedCost(neighbor, goal);
                    openSet.Enqueue(new PathNode(neighbor, fScore));
                }
            }
        }

        return null; // 경로를 찾지 못함
    }

    /// <summary>
    /// 탐색이 완료된 경로를 역추적하여 월드 좌표 리스트로 만듭니다.
    /// </summary>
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


    // ===================================================================
    //                   Obstacle & Tile Analysis Methods
    // ===================================================================

    /// <summary>
    /// 특정 셀이 이동 가능한지 판단합니다. (A* 알고리즘의 경로 계산 시 사용)
    /// </summary>
    private bool IsWalkable(Vector3Int cellPos)
    {
        if (!tilemap.HasTile(cellPos)) return false;

        Vector3 worldPos = tilemap.GetCellCenterWorld(cellPos);
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.15f);

        if (hits.Length == 0) return true;

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player")) continue;

            // FarmController 또는 CropFieldController가 있다면 다른 콜라이더와 상관없이 항상 '이동 가능'으로 판단
            if (hit.gameObject.GetComponent<FarmController>() != null ||
                hit.gameObject.GetComponent<CropFieldController>() != null ||
                hit.gameObject.GetComponent<ConstructionFieldController>() != null)
            {
                continue;
            }

            // isTrigger가 꺼진(solid) 콜라이더가 하나라도 있으면 '이동 불가'
            if (!hit.isTrigger) return false;
        }

        return true;
    }

    /// <summary>
    /// 특정 셀이 상호작용이 불가능한 '장애물'인지 판단합니다. (목표 지점 설정 시 사용)
    /// </summary>
    private bool IsObstacle(Vector3Int cellPos)
    {
        if (!tilemap.HasTile(cellPos)) return false;

        Vector3 worldPos = tilemap.GetCellCenterWorld(cellPos);
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.15f);

        if (hits.Length == 0) return false;

        foreach (var hit in hits)
        {
            // FarmController 또는 CropFieldController는 상호작용 대상이므로 '장애물 아님'으로 판단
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
    /// 시작 셀로부터 연결된 모든 장애물 셀들의 그룹을 찾습니다.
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

            // 장애물 판단을 IsObstacle 함수로 일원화하여 일관성 확보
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
    /// 장애물 그룹의 경계에 있는 이동 가능한 '외곽 셀'들을 찾습니다.
    /// </summary>
    private List<Vector3Int> GetOuterAdjacentCells(HashSet<Vector3Int> obstacleGroup)
    {
        var outerCells = new List<Vector3Int>();
        foreach (var cell in obstacleGroup)
        {
            foreach (var neighbor in GetNeighbors(cell))
            {
                // 장애물 그룹의 일부가 아니고, 이동 가능하며, 아직 목록에 없다면 추가
                if (!obstacleGroup.Contains(neighbor) && IsWalkable(neighbor) && !outerCells.Contains(neighbor))
                {
                    outerCells.Add(neighbor);
                }
            }
        }
        return outerCells;
    }

    /// <summary>
    /// 외곽 셀 후보들 중에서 최종 목표 지점과 캐릭터 위치를 모두 고려하여 가장 좋은 위치를 선택합니다.
    /// </summary>
    private Vector3Int GetNearestGoalCell(List<Vector3Int> candidates, Vector3 goalWorldPos, Vector3 characterWorldPos)
    {
        Vector3Int bestCell = candidates[0];
        float bestScore = float.MaxValue;

        // 목표와의 거리에 더 높은 가중치를 두어, 최대한 목표에 가까운 곳을 선택하도록 함
        const float goalWeight = 0.7f;
        const float characterWeight = 0.3f;

        foreach (var cell in candidates)
        {
            Vector3 cellCenter = tilemap.GetCellCenterWorld(cell);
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
    /// 현재 셀의 상하좌우 이웃 셀들을 반환합니다.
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
    /// 현재 위치에서 목표 위치까지의 예상 비용(Heuristic)을 맨해튼 거리 방식으로 계산합니다.
    /// </summary>
    private float GetEstimatedCost(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    /// <summary>
    /// A* 알고리즘의 OpenSet에서 사용할 우선순위 큐 노드입니다.
    /// </summary>
    private class PathNode : System.IComparable<PathNode>
    {
        public Vector3Int position;
        public float cost; // fScore (g+h)

        public PathNode(Vector3Int pos, float c)
        {
            position = pos;
            cost = c;
        }

        // 비용(cost)이 낮은 노드가 더 높은 우선순위를 갖도록 비교
        public int CompareTo(PathNode other)
        {
            return cost.CompareTo(other.cost);
        }
    }


    // ===================================================================
    //                            Unity Methods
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

#if UNITY_EDITOR
    /// <summary>
    /// Scene 뷰에서 이동 가능/불가능 타일을 시각적으로 표시합니다.
    /// </summary>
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

        if (debugPathCells.Count > 0)
        {
            foreach (var entry in debugPathCells)
            {
                Vector3 cellCenter = tilemap.GetCellCenterWorld(entry.Key);
                Gizmos.color = entry.Value;
                Gizmos.DrawCube(cellCenter, Vector3.one * 0.95f);
            }
        }
    }
#endif
}