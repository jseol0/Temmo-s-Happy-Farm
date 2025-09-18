using UnityEngine;

public enum AchievementType
{
    Crop,
    Fruit
}
[CreateAssetMenu(fileName = "AchievementDefinition", menuName = "Achievement/AchievementDefinition")]
public class AchievementDefinition : ScriptableObject
{
    public AchievementType type; // 업적 타입
    public string achievementName; // 업적 이름
    public string     achievementDescription; // 업적 설명
    public int        requiredCount         ; // 업적 달성에 필요한 횟수
    public RewardType rewardType            ; // 업적 완료 시 보상 타입
    public string     rewardValue           ; // 업적 완료 시 보상 값
}   
