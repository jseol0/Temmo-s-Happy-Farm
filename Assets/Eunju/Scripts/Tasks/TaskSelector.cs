using System.Collections.Generic;
using UnityEngine;

/// 캐릭터가 우선순위 + 거리 기반으로 작업을 선택할 수 있게 해주는 클래스
/// 이제 각 캐릭터마다 TaskSelector를 따로 가질 수 있도록 Singleton 제거됨
public class TaskSelector : MonoBehaviour
{
    // 그룹 우선순위 (숫자가 작을수록 더 빠름)
    [HideInInspector]
    public Dictionary<TaskGroup, int> taskGroupPriorities = new();

    // TaskType → TaskGroup 매핑
    [HideInInspector]
    public Dictionary<TaskType, TaskGroup> typeToGroup = new();

    void Awake()
    {
        InitializeMappings(); // 우선순위 & 그룹 매핑 초기화
    }

    public void InitializeMappings()
    {
        // 그룹 우선순위 기본값 (원하는 순서로 수정 가능)
        taskGroupPriorities = new Dictionary<TaskGroup, int>()
        {
            { TaskGroup.Plant,   1 },
            { TaskGroup.Water,   2 },
            { TaskGroup.Harvest, 3 },
            { TaskGroup.Chop,    4 },
            { TaskGroup.Storage,  5 }
        };

        // TaskType → TaskGroup 매핑
        typeToGroup = new Dictionary<TaskType, TaskGroup>()
        {
            { TaskType.WaterGround, TaskGroup.Water },
            { TaskType.FillTrough,  TaskGroup.Water },
            { TaskType.FillWater,  TaskGroup.Water },
            { TaskType.Plant,       TaskGroup.Plant },
            { TaskType.Harvest,     TaskGroup.Harvest },
            { TaskType.Chop,        TaskGroup.Chop },
            { TaskType.Pickup,      TaskGroup.Storage },
            { TaskType.Storage,      TaskGroup.Storage }
        };
    }

    /// 현재 캐릭터 위치에서 가장 적절한 작업을 선택 (예약되지 않은 + 갈 수 있는)
    public Task GetBestTask(CharacterController self)
    {
        // 예약 안 되고, 캐릭터가 할 수 있는 작업만 후보로
        var candidates = new List<Task>();
        foreach (var task in TaskManager.Instance.allTasks)
        {
            if (task.isAssigned || task.reservedBy != null)
                continue;

            if (!self.allowedTaskTypes.Contains(task.type))
                continue;

            if (!typeToGroup.ContainsKey(task.type))
                continue;

            candidates.Add(task);
        }

        if (candidates.Count == 0)
            return null; // 할 수 있는 작업이 아예 없음

        // 우선순위, 거리순으로 후보 정렬
        candidates.Sort((a, b) =>
        {
            // 우선순위 비교
            int priorityA = taskGroupPriorities.ContainsKey(typeToGroup[a.type]) ? taskGroupPriorities[typeToGroup[a.type]] : 99;
            int priorityB = taskGroupPriorities.ContainsKey(typeToGroup[b.type]) ? taskGroupPriorities[typeToGroup[b.type]] : 99;

            int priorityCompare = priorityA.CompareTo(priorityB);
            if (priorityCompare != 0)
                return priorityCompare; // 우선순위가 다르면 그걸로 정렬

            // 우선순위가 같으면 거리 비교
            float distA = Vector3.Distance(self.transform.position, a.targetPosition);
            float distB = Vector3.Distance(self.transform.position, b.targetPosition);
            return distA.CompareTo(distB);
        });

        // 정렬된 후보 중, '실제로 경로가 있는' 첫 번째 작업을 선택
        foreach (var bestCandidate in candidates)
        {
            // 경로 탐색
            var path = Pathfinding.Instance.FindPath(self.transform.position, bestCandidate.targetPosition, self);

            if (path != null && path.Count > 0)
            {
                //최종 반환 (찜 허용)
                return bestCandidate;
            }
        }

        // 정렬된 모든 후보가 경로 탐색에 실패함
        return null;
    }
}
