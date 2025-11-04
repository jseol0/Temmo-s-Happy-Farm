using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public int gold;
    public int cropPoint;
    public int treePoint;
    public int characterPoint;
    public List<int> CropCount;
    public List<int> CropHarvestCount;
    public List<int> FruitCount;
    public List<int> FruitHarvestCount;
    public List<int> AnimalItemCount;
    public List<int> PotionCount;
    public List<int> CreatePotionCount;
    public List<int> PotionCost;
    public List<bool> CreatePotion;
    public List<bool> SalePotion;
    public List<bool> UnlockedCrops;
    public List<bool> UnlockedFruits;
    public List<bool> UnlockedPotions;
    public List<bool> UnlockedAnimalItem;
    public List<AchievementProgress> achievementProgresses;
    public List<CharacterData> characterDataList;

    public PlayerData()
    {
        gold = 10000;
        cropPoint = 10000;
        treePoint = 10000;
        characterPoint = 10000;

        CropCount = new List<int>(new int[14]);
        CropHarvestCount = new List<int>(new int[14]);
        FruitCount = new List<int>(new int[4]);
        FruitHarvestCount = new List<int>(new int[4]);
        AnimalItemCount = new List<int>(new int[2]);
        PotionCount = new List<int>(new int[22]);
        CreatePotionCount = new List<int>(new int[22]);
        PotionCost = new List<int> { 10, 15, 23, 29, 35, 39, 46, 51, 59, 65, 90, 180, 270, 345, 435, 585, 630, 690, 918, 1062, 1170, 1620 };
        SalePotion = new List<bool>(new bool[22]);
        CreatePotion = new List<bool>(new bool[22]);
        UnlockedCrops = new List<bool> { true, false, false, false, false, false, false, false, false, false, false, false, false, false };
        UnlockedFruits = new List<bool> { true, false, false, false };
        UnlockedPotions = new List<bool> { true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false };
        UnlockedAnimalItem = new List<bool> { false, false };
        achievementProgresses = new List<AchievementProgress>();
        characterDataList = new List<CharacterData>();
    }

    public void AddCrop(int index)
    {
        CropCount[index]++;
        CropHarvestCount[index]++;
        EventManager.Trigger(new CropCountChanged { index = index, newCount = CropCount[index] });
    }

    public void AddFruit(int index)
    {
        FruitCount[index]++;
        FruitHarvestCount[index]++;
        EventManager.Trigger(new FruitCountChanged { index = index, newCount = FruitCount[index] });
    }

    public void AddAnimalItem(int index)
    {
        AnimalItemCount[index]++;
        UnlockedAnimalItem[index] = true;
        EventManager.Trigger(new AnimalItemCountChanged { index = index, newCount = AnimalItemCount[index] });
    }

    public void AddPotion(int index)
    {
        PotionCount[index]++;
        CreatePotionCount[index]++;
        EventManager.Trigger(new PotionCountChanged { index = index, newCount = PotionCount[index] });
    }

    public void SpendCrop(int index, int count)
    {
        if (index < 0 || index >= CropCount.Count || CropCount[index] < count)
            return;
        Debug.Log("SpendCrop Check: " + index + ", " + count + ", OldCount: " + CropCount[index]);
        CropCount[index] -= count;
        Debug.Log("SpendCrop: " + index + ", " + count + ", NewCount: " + CropCount[index]);
        EventManager.Trigger(new CropCountChanged { index = index, newCount = CropCount[index] });
    }

    public void SpendFruit(int index, int count)
    {
        if (index < 0 || index >= FruitCount.Count || FruitCount[index] < count)
            return;
        FruitCount[index] -= count;
        EventManager.Trigger(new FruitCountChanged { index = index, newCount = FruitCount[index] });
    }

    public void SpendAnimalItem(int index, int count)
    {
        if (index < 0 || index >= AnimalItemCount.Count || AnimalItemCount[index] < count)
            return;
        AnimalItemCount[index] -= count;
        EventManager.Trigger(new AnimalItemCountChanged { index = index, newCount = AnimalItemCount[index] });
    }

    public void SpendPotion(int index, int count)
    {
        if (index < 0 || index >= PotionCount.Count || PotionCount[index] < count)
            return;
        PotionCount[index] -= count;
        EventManager.Trigger(new PotionCountChanged { index = index, newCount = PotionCount[index] });
    }
}
