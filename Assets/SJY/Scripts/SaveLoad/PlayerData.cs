using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public string startTime;

    public int gold = 10;
    public int cropPoint = 0;
    public int treePoint = 0;

    //업적
    public List<AchievementProgress> achievementProgresses = new List<AchievementProgress>();

    //작물수확
    public List<int> CropCount = new List<int>();
    public List<int> FruitCount = new List<int>();
    public List<int> AnimalItemCount = new List<int>(); // 0 Egg , 1 Milk

    //해금 상태
    public List<bool> UnlockedCrops = new List<bool>();
    public List<bool> UnlockedFruits = new List<bool>();

    public event Action<int> OnCropCountChanged;
    public event Action<int> OnFruitCountChanged;

    public PlayerData()
    {
        for (int i = 0; i < 14; i++)
        {
            CropCount.Add(0);
            if (i == 0)
                UnlockedCrops.Add(true);
            else
                UnlockedCrops.Add(false);
        }

        for (int i = 0; i < 4; i++)
        {
            FruitCount.Add(0);
            if (i == 0)
                UnlockedFruits.Add(true);
            else
                UnlockedFruits.Add(false);
        }
    }

    public void AddCrop(int index)
    {
        CropCount[index]++;
        OnCropCountChanged?.Invoke(index);
    }

    public void AddFruit(int index)
    {
        FruitCount[index]++;
        OnFruitCountChanged?.Invoke(index);
    }
}
