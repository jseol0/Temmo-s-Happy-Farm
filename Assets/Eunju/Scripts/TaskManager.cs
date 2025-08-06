using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;
    public List<Task> allTasks = new();
    public float autoScanInterval = 2f;

    void Awake() => Instance = this;

    public void AddTask(Task task)
    {
        if (allTasks.Any(t => t.targetPosition == task.targetPosition && t.type == task.type && !t.IsReservedOrAssigned()))
            return;

        allTasks.Add(task);

        //Debug.Log($"[TaskManager] Task 추가됨: {task.type} @ {task.targetPosition}");
    }

    public void RemoveTask(Task task) => allTasks.Remove(task);

    public void ClearAllTasks() => allTasks.Clear();


    // 씬에서 캐릭터별로 예약한 작업 구분
    void OnDrawGizmos()
    {
        if (!Application.isPlaying || Instance == null) return;

        foreach (var task in allTasks)
        {
            Color gizmoColor;

            if (task.reservedBy != null)
            {
                gizmoColor = task.reservedBy.debugColor; // 캐릭터에 설정된 색상
            }
            else
            {
                gizmoColor = new Color(1f, 1f, 1f, 0.3f); // 예약되지 않은 작업은 반투명 흰색
            }

            Gizmos.color = gizmoColor;
            Gizmos.DrawSphere(task.targetPosition, 0.2f);
        }
    }

}
