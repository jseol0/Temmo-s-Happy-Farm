using UnityEngine;

[CreateAssetMenu(fileName = "AchievementDefinition", menuName = "Achievement/AchievementDefinition")]
public class AchievementDefinition : ScriptableObject
{
    public string achievementName;
    public string achievementDescription;
    public int requiredCount;
}
