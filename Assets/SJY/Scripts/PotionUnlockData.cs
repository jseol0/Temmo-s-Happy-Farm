using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[SerializeField]
public class PotionRequirement
{
    //public int targetPotionIndex;
    //public int requiredCount;
    public DataType dataType;
    public int targetIndex;
}

[SerializeField]
public class PotionUnlockCondition
{
    public int potionIndex;
    public List<PotionRequirement> requirements = new List<PotionRequirement>();
}

public static class PotionUnlockData
{
    public static List<PotionUnlockCondition> Conditions { get; private set; } = new List<PotionUnlockCondition>();

    public static void Initialize()
    {
        Conditions.Clear();

        // PotionDataManager에서 모든 포션 불러오기
        var potions = PotionDataManager.Instance.GetAllPotions();
        if (potions == null || potions.Count == 0)
        {
            Debug.LogWarning("PotionUnlockData.Initialize() : PotionData가 없습니다!");
            return;
        }

        foreach (var potion in potions)
        {
            var condition = new PotionUnlockCondition { potionIndex = potion.index };

            if (potion.index == 0)
            {
                Conditions.Add(condition);
                continue;
            }

            foreach (var required in potion.RequiredCrops)
            {
                if (required == null)
                {
                    Debug.LogWarning($"PotionUnlockData: {potion.name}의 RequiredCrops 중 null 발견");
                    continue;
                }

                condition.requirements.Add(new PotionRequirement
                {
                    dataType = required.DataType,
                    targetIndex = required.index
                });
            }

            Conditions.Add(condition);
        }
    }

    public static bool CanUnlock(int potionIndex)
    {
        var cond = Conditions.Find(c => c.potionIndex == potionIndex);
        if (cond == null)
        {
            Debug.LogWarning($"[PotionUnlockData] {potionIndex}번 포션의 해금조건이 없습니다.");
            return false;
        }

        // 0번 포션은 무조건 해금
        if (potionIndex == 0)
            return true;

        foreach (var req in cond.requirements)
        {
            switch (req.dataType)
            {
                case DataType.CropData:
                    if (!SaveManager.Instance.nowPlayer.UnlockedCrops[req.targetIndex])
                        return false;
                    break;

                case DataType.FruitData:
                    if (!SaveManager.Instance.nowPlayer.UnlockedFruits[req.targetIndex])
                        return false;
                    break;

                case DataType.AnimalItemData:
                    if (!SaveManager.Instance.nowPlayer.UnlockedAnimalItem[req.targetIndex])
                        return false;
                    break;
            }
        }

        Debug.Log($"[PotionUnlockData] {potionIndex}번 포션 해금 조건 충족");
        return true;
    }
}