using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using UnityEngine;

[SerializeField]
public class FruitRequirement
{
    public int targetFruitIndex;
    public int requiredCount;

    public FruitRequirement(int targetFruitIndex, int requiredCount)
    {
        this.targetFruitIndex = targetFruitIndex;
        this.requiredCount = requiredCount;
    }
}

[SerializeField]
public class FruitUnlockCondition
{
    public int fruitIndex;
    public List<FruitRequirement> requirements = new List<FruitRequirement>();

    public FruitUnlockCondition(int fruitIndex, List<FruitRequirement> requirements)
    {
        this.fruitIndex = fruitIndex;
        this.requirements = requirements;
    }
}

public static class FruitUnlockData
{
    public static List<FruitUnlockCondition> Conditions = new List<FruitUnlockCondition>
    {
        // 1번(인덱스 0) 기본 작물 → 조건 없음
        new FruitUnlockCondition(0, new List<FruitRequirement>()),

        // 2번(인덱스 1) → 1번(인덱스 0) 30개 수확
        new FruitUnlockCondition(1, new List<FruitRequirement>
        {
            new FruitRequirement(0, 30)
        }),

        // 3번(인덱스 2) → 1번(0) 90개, 2번(1) 30개 수확
        new FruitUnlockCondition(2, new List<FruitRequirement>
        {
            new FruitRequirement(0, 90),
            new FruitRequirement(1, 30)
        }),

        // 4번(인덱스 3) → 1번(0) 150개, 2번(1) 90개, 3번(2) 30개 수확
        new FruitUnlockCondition(3, new List<FruitRequirement>
        {
            new FruitRequirement(0, 150),
            new FruitRequirement(1, 90),
            new FruitRequirement(2, 30)
        }),
    };
}
