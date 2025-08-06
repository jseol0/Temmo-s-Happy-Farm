using UnityEngine;

[CreateAssetMenu(fileName = "AchievementDefinition", menuName = "Achievement/AchievementDefinition")]
public class AchievementDefinition : ScriptableObject
{
    public string achievementName;
    public string achievementDescription;
    public int requiredCount;
    public RewardType rewardType; // 업적 완료 시 보상 타입
}
