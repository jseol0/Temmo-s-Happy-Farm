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
    //�� �� ������ �����͵�
    //ex) �ɼ� ������

    public List<AchievementProgress> achievementProgresses = new List<AchievementProgress>();
    public bool isSaved = false;
}
