using System.Collections.Generic;
using UnityEngine;

[SerializeField]
public class PotionRequirement
{
    public int targetPotionIndex;
    public int requiredCount;
}

[SerializeField]
public class PotionUnlockCondition
{
    public int potionIndex;
    public List<PotionRequirement> requirements = new List<PotionRequirement>();
}

public static class PotionUnlockData
{
    public static List<PotionUnlockCondition> Conditions = GenerateConditions();

    private static List<PotionUnlockCondition> GenerateConditions()
    {
        var list = new List<PotionUnlockCondition>();

        // 1번 포션(인덱스 0)은 기본 해금
        for (int i = 1; i < 23; i++)
        {
            var cond = new PotionUnlockCondition { potionIndex = i };

            if (i >= 1) cond.requirements.Insert(0, new PotionRequirement { targetPotionIndex = i - 1, requiredCount = 10 });

            list.Add(cond);
        }

        return list;
    }
}