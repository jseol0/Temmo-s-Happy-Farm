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
    public List<int> PotionCount = new List<int>();

    //해금 상태
    public List<bool> UnlockedCrops = new List<bool>();
    public List<bool> UnlockedFruits = new List<bool>();

    public event Action<int> OnCropCountChanged;
    public event Action<int> OnFruitCountChanged;
    public event Action<int> OnPotionCountChanged;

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

        for (int i = 0; i < 2; i++)
        {
            AnimalItemCount.Add(0);
        }

        for (int i = 0; i < 22; i++)
        {
            PotionCount.Add(0);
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

    public void AddAnimalItem(int index)
    {
        AnimalItemCount[index]++;
        // OnAnimalItemCountChanged?.Invoke(index); // 이벤트가 필요하다면 추가
    }

    public void AddPotion(int index)
    {
        PotionCount[index]++;
        OnPotionCountChanged?.Invoke(index);
    }

    public void SpendCrop(int index, int count)
    {
        if (index < 0 || index >= CropCount.Count || CropCount[index] < count)
            return;
        CropCount[index] -= count;
        OnCropCountChanged?.Invoke(index);
    }

    public void SpendFruit(int index, int count)
    {
        if (index < 0 || index >= FruitCount.Count || FruitCount[index] < count)
            return;
        FruitCount[index] -= count;
        OnFruitCountChanged?.Invoke(index);
    }

    public void SpendAnimalItem(int index, int count)
    {
        if (index < 0 || index >= AnimalItemCount.Count || AnimalItemCount[index] < count)
            return;
        AnimalItemCount[index] -= count;
        // OnAnimalItemCountChanged?.Invoke(index); // 이벤트가 필요하다면 추가
    }

    public void SpendPotion(int index, int count)
    {
        if (index < 0 || index >= PotionCount.Count || PotionCount[index] < count)
            return;
        PotionCount[index] -= count;
        OnPotionCountChanged?.Invoke(index);
    }

    //public bool CheckIngredientsCount(List<string> name, List<int> count)
    //{
    //    return true;
    //}
    /*
        SpentCrop
        SpentFruit
        SpentAnimalItem

        CheckingredientsCount
     */

}
