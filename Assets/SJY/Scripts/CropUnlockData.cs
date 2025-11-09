using System;
using System.Collections.Generic;

[Serializable]
public class CropRequirement
{
    public int targetCropIndex;
    public int requiredCount;
}

[Serializable]
public class CropUnlockCondition
{
    public int cropIndex;
    public List<CropRequirement> requirements = new List<CropRequirement>();
}

public static class CropUnlockData
{
    public static List<CropUnlockCondition> Conditions = GenerateConditions();

    private static List<CropUnlockCondition> GenerateConditions()
    {
        var list = new List<CropUnlockCondition>();

        // 1번 작물(인덱스 0)은 기본 해금
        for (int i = 1; i < 14; i++)
        {
            var cond = new CropUnlockCondition { cropIndex = i };

            //if (i >= 1) cond.requirements.Insert(0, new CropRequirement { targetCropIndex = i - 1, requiredCount = 50 });
            //if (i >= 2) cond.requirements.Insert(0, new CropRequirement { targetCropIndex = i - 2, requiredCount = 150 });
            //if (i >= 3) cond.requirements.Insert(0, new CropRequirement { targetCropIndex = i - 3, requiredCount = 300 });

            //테스트를 위해 해금조건 수정
            cond.requirements.Insert(0, new CropRequirement { targetCropIndex = i - 1, requiredCount = 1 });

            list.Add(cond);
        }

        return list;
    }
}
