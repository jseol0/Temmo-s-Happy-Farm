using UnityEngine;
using UnityEngine.EventSystems;

/// 마우스 클릭 입력을 감지하여 괭이질 작업 생성
public class MouseInputHandler : MonoBehaviour
{
    public TaskType currentTool = TaskType.Plant; // 기본 도구는 괭이

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // UI 클릭이면 무시
            if (EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("UI 클릭 중 - 작업 등록 안 함");
                return;
            }

            // 클릭 위치 타일 계산
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int cellPos = FarmManager.Instance.tilemap.WorldToCell(mouseWorldPos);
            Vector3 centerWorldPos = FarmManager.Instance.tilemap.GetCellCenterWorld(cellPos);

            if (currentTool == TaskType.Plant)
            {
                Task hoeTask = new Task(TaskType.Plant, centerWorldPos);
                TaskManager.Instance.AddTask(hoeTask);
                Debug.Log($"[MouseInput] 괭이질 작업 등록됨 @ {cellPos}");
            }
        }
    }
}
