using UnityEngine;
using UnityEngine.EventSystems;

public class MousePlantTaskSpawner : MonoBehaviour
{
    public TaskType taskToCreate = TaskType.Plant;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;

            CropFieldController closest = FindClosestCropField(mouseWorldPos);

            if (closest != null)
            {
                Vector2 taskPos = closest.transform.position;
                Task task = new Task(taskToCreate, taskPos);
                TaskManager.Instance.AddTask(task);

                Debug.Log($"¾¾¾Ñ ½É±â ÀÛ¾÷ µî·ÏµÊ @ {taskPos}");
            }
        }
    }

    CropFieldController FindClosestCropField(Vector3 mousePos)
    {
        // Unity 6 ¹æ½Ä
        CropFieldController[] allFields = Object.FindObjectsByType<CropFieldController>(FindObjectsSortMode.None);
        float minDist = float.MaxValue;
        CropFieldController closest = null;

        foreach (var field in allFields)
        {
            float dist = Vector2.Distance(field.transform.position, mousePos);
            if (dist < minDist)
            {
                minDist = dist;
                closest = field;
            }
        }

        return closest;
    }
}
