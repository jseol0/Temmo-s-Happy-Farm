using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Mono.Cecil.Cil;
using NUnit.Framework.Constraints;

public class AchievementUI : MonoBehaviour
{
    public TextMeshProUGUI nameText       ;
    public TextMeshProUGUI descriptionText;

    public TextMeshProUGUI actionCountText  ;
    public TextMeshProUGUI requiredCountText;

    public Image achievedImage; // 업적 완료 이미지

    public Button     claimButton ;
    public GameObject claimedImage; // 보상 수령 완료 이미지

    public Image           rewardIcon     ;
    public TextMeshProUGUI rewardValueText;

    private Sprite[] sprites;

    private AchievementProgress progress;

    public void Awake()
    {
        achievedImage.gameObject.SetActive(false);
        claimedImage.gameObject.SetActive(false);
    }
    public void SetData(AchievementProgress data)
    {
        var sprites = AchievementManager.Instance.rewardSprites;
        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogError("스프라이트 시트를 불러오지 못했습니다.");
            return;
        }
        
        progress = data;
        nameText         .text = progress.achievementName;
        descriptionText  .text = progress.achievementDescription;
        actionCountText  .text = $"{progress.actionCount}";
        requiredCountText.text = $"{AchievementManager.Instance.achievementDefinitions.Find(d => d.achievementName == progress.achievementName)?.requiredCount}";

        achievedImage    .gameObject.SetActive(progress.isAchieved && !progress.isRewardClaimed);
        claimButton      .gameObject.SetActive(progress.isAchieved);
        claimButton      .interactable = progress.isAchieved && !progress.isRewardClaimed;
        claimedImage     .SetActive(progress.isRewardClaimed);

        switch (progress.rewardType)
        {
            case RewardType.Gold:
                rewardIcon.sprite = sprites[868];
                break;
            case RewardType.Crop:
                rewardIcon.sprite = sprites[1233];
                break;
            case RewardType.Tree:
                rewardIcon.sprite = sprites[116];
                break;
            default:
                rewardIcon.sprite = sprites[626];
                break;
        }
        rewardValueText.text = progress.rewardValue;
    }

    public void OnClickClaim() // 보상 수령 버튼 클릭
    {
        claimedImage.SetActive(true);
        AchievementManager.Instance.ClaimReward(progress.achievementName, progress.rewardType);
    }

    private void OnEnable() // 업적 변경 이벤트 구독
    {
        AchievementManager.Instance.OnAchievementChanged += OnAchievementChanged;
    }
    private void OnDisable() // 업적 변경 이벤트 구독 해제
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