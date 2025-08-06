using System.Collections.Generic;
using UnityEngine;

public class FarmTaskGenerator : MonoBehaviour
{
    public void RegisterPlantingTasks(FarmController farm)
    {
        foreach (var crop in farm.GetCrops())
        {
            if (!crop.isPlanted)  // 심어지지 않은 타일만 Task 생성
            {
                var task = new Task(TaskType.Plant, crop.transform.position, crop.gameObject);
                TaskManager.Instance.AddTask(task);
            }
        }
    }

    public void RegisterWateringTasks(FarmController farm)
    {
        foreach (var crop in farm.GetCrops())
        {
            if (crop.isPlanted && !crop.isWatered) // 심어져 있고, 물 안 준 타일만
            {
                var task = new Task(TaskType.WaterGround, crop.transform.position, crop.gameObject);
                TaskManager.Instance.AddTask(task);
            }
        }
    }

    public void RegisterHarvestTasks(FarmController farm)
    {
        foreach (var crop in farm.GetCrops())
        {
            if (crop.IsReadyToHarvest())  // 심어져 있고 수확 안 된 타일만
            {
                var task = new Task(TaskType.Harvest, crop.transform.position, crop.gameObject);
                TaskManager.Instance.AddTask(task);
            }
        }
    }
}
