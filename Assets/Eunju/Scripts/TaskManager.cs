using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;
    public List<Task> allTasks = new();
    public float autoScanInterval = 2f;

    void Awake() => Instance = this;

    void Start()
    {
        InvokeRepeating(nameof(ScanAndGenerateTasks), 0f, autoScanInterval);
    }

    public void AddTask(Task task)
    {
        if (allTasks.Any(t => t.targetPosition == task.targetPosition && t.type == task.type && !t.IsReservedOrAssigned()))
            return;

        allTasks.Add(task);
    }

    public void RemoveTask(Task task) => allTasks.Remove(task);

    public void ClearAllTasks() => allTasks.Clear();

    public void ScanAndGenerateTasks()
    {
        // 마른 땅 → WaterGround Task 생성
        foreach (var cellPos in FarmManager.Instance.GetDryTiles())
        {
            Vector2 worldPos = FarmManager.Instance.tilemap.GetCellCenterWorld(cellPos);
            if (allTasks.Any(t => t.targetPosition == worldPos && t.type == TaskType.WaterGround) ||
                FarmManager.Instance.IsWet(cellPos)) continue;

            AddTask(new Task(TaskType.WaterGround, worldPos));
        }

        // 나무 수확 → Chop Task 생성
        foreach (var tree in FarmManager.Instance.GetTreesWithFruit())
        {
            Vector2 pos = tree.transform.position;
            if (allTasks.Any(t => t.targetPosition == pos && t.type == TaskType.Chop)) continue;

            AddTask(new Task(TaskType.Chop, pos, tree.gameObject));
        }

        // 동물 물통 → FillTrough Task 생성
        foreach (var trough in Object.FindObjectsByType<WaterTrough>(FindObjectsSortMode.None))
        {
            if (trough.IsEmpty() && !allTasks.Any(t => t.targetPosition == (Vector2)trough.transform.position && t.type == TaskType.FillTrough))
            {
                AddTask(new Task(TaskType.FillTrough, trough.transform.position, trough.gameObject));
            }
        }
    }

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
