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

    /// 현재 캐릭터 위치에서 가장 적절한 작업을 선택 (예약되지 않은 작업만)
    public Task GetBestTask(CharacterController self)
    {
        Task bestTask = null;
        float bestDist = float.MaxValue;
        int bestPriority = int.MaxValue;

        foreach (var task in TaskManager.Instance.allTasks)
        {
            if (task.isAssigned || task.reservedBy != null)
                continue;

            // 1. 캐릭터가 허용하지 않은 작업은 스킵
            if (!self.allowedTaskTypes.Contains(task.type))
                continue;

            // 2. 그룹 매핑 안 되어있으면 스킵
            if (!typeToGroup.ContainsKey(task.type))
                continue;

            var group = typeToGroup[task.type];
            int priority = taskGroupPriorities.ContainsKey(group) ? taskGroupPriorities[group] : 99;
            float dist = Vector3.Distance(self.transform.position, task.targetPosition);

            //Debug.Log($"[Selector] 후보: {task.type} | 그룹: {group} | 우선순위: {priority} | 거리: {dist}");

            if (priority < bestPriority || (priority == bestPriority && dist < bestDist))
            {
                bestTask = task;
                bestDist = dist;
                bestPriority = priority;
            }
        }

        if (bestTask != null)
        {
            var group = typeToGroup[bestTask.type];
            //Debug.Log($"선택됨: {bestTask.type} @ {bestTask.targetPosition} | 그룹: {group} | 우선순위: {taskGroupPriorities[group]}");
        }

        return bestTask;
    }
}
