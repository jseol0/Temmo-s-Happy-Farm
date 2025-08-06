using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;

    public TextMeshProUGUI actionCountText;
    public TextMeshProUGUI requiredCountText;

    public Image achievedImage; // 업적 완료 이미지

    public Button claimButton;
    public GameObject claimedImage; // 보상 수령 완료 이미지

    private AchievementProgress progress;

    public void Awake()
    {
        achievedImage.gameObject.SetActive(false);
        claimedImage.gameObject.SetActive(false);
    }
    public void SetData(AchievementProgress data)
    {
        progress = data;
        nameText.text = progress.achievementName;
        descriptionText.text = progress.achievementDescription;
        actionCountText.text = $"{progress.actionCount}";
        requiredCountText.text = $"{AchievementManager.Instance.achievementDefinitions.Find(d => d.achievementName == progress.achievementName)?.requiredCount}";
        achievedImage.gameObject.SetActive(progress.isAchieved && !progress.isRewardClaimed);
        claimButton.gameObject.SetActive(progress.isAchieved);
        claimButton.interactable = progress.isAchieved && !progress.isRewardClaimed;
        claimedImage.SetActive(progress.isRewardClaimed);
    }

    public void OnClickClaim()
    {
        claimedImage.SetActive(true);
        AchievementManager.Instance.ClaimReward(progress.achievementName, progress.rewardType);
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