using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI actionCountText;
    public TextMeshProUGUI requiredCountText;
    public TextMeshProUGUI statusText;
    public Button claimButton;
    public RectTransform claimedImage;

    private AchievementProgress progress;

    public void Awake()
    {
        claimedImage.gameObject.SetActive(false);
    }
    public void SetData(AchievementProgress data)
    {
        progress = data;
        nameText.text = progress.achievementName;
        descriptionText.text = progress.achievementDescription;
        actionCountText.text = $"{progress.actionCount}";
        requiredCountText.text = $"{AchievementManager.Instance.achievementDefinitions.Find(d => d.achievementName == progress.achievementName)?.requiredCount}";
        statusText.text = progress.isAchieved ? progress.isRewardClaimed ? "Claimed" : "Clear" : "In Progress";
        claimButton.interactable = progress.isAchieved && !progress.isRewardClaimed;
        claimedImage.gameObject.SetActive(progress.isRewardClaimed);
    }

    public void OnClickClaim()
    {
        claimedImage.gameObject.SetActive(true);
        AchievementManager.Instance.ClaimReward(progress.achievementName);
    }

    private void OnEnable()
    {
        AchievementManager.Instance.OnAchievementChanged += OnAchievementChanged;
    }
    private void OnDisable()
    {
        AchievementManager.Instance.OnAchievementChanged -= OnAchievementChanged;
    }
    private void OnAchievementChanged(string name)
    {
        if (progress.achievementName == name)
            SaveManager.Instance.nowPlayer.achievementProgresses = AchievementManager.Instance.achievementProgresses;
            SetData(progress);
    }
}