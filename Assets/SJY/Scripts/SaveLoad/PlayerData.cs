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

    public PlayerData()
    {
        for (int i = 0; i < 14; i++)
        {
            CropCount.Add(0);
        }

        for (int i = 0; i < 4; i++)
        {
            FruitCount.Add(0);
        }
    }
}
