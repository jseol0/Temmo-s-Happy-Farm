using UnityEngine;
using System.Collections.Generic;

#region Achievement Data

// 플레이어 진행 데이터 (저장용)
[System.Serializable]
public class AchievementProgress
{
    public AchievementType type; // 업적 타입 (작물, 과일)
    public string achievementName;
    public string achievementDescription;
    public int actionCount;
    public int requiredCount;
    public bool isAchieved; // 업적 달성 여부
    public bool isRewardClaimed; // 보상 수령 여부
    public RewardType rewardType; // 업적 완료 시 보상 타입
    public string rewardValue; // 업적 완료 시 보상 값
}

public enum RewardType
{
    Default,
    Gold,
    Crop,
    Tree,
    Character
}
#endregion

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    public Sprite[] rewardSprites;

    public List<AchievementDefinition> achievementDefinitions = new List<AchievementDefinition>(); // 업적 정의 리스트
    public List<AchievementProgress> achievementProgresses = new List<AchievementProgress>(); // 플레이어 진행 데이터 리스트
    public List<AchievementProgress> fruitAchievements = new List<AchievementProgress>();
    public List<AchievementProgress> cropAchievements = new List<AchievementProgress>();
    public event System.Action<string> OnAchievementChanged; // 업적 변경 이벤트
    public event System.Action OnAchievementClaimed; // 업적 보상 수령 이벤트

    private void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        rewardSprites = Resources.LoadAll<Sprite>("Icons");
    }

    // 업적 정의를 기반으로 진행 데이터 초기화
    public void LoadAchievements()
    {
        achievementDefinitions = new List<AchievementDefinition>(Resources.LoadAll<AchievementDefinition>("Achievements")); // "Achievements" 폴더에서 업적 정의 로드

        foreach (var def in AchievementManager.Instance.achievementDefinitions)
        {
            AchievementProgress saved = SaveManager.Instance.nowPlayer.achievementProgresses.Find(p => p.achievementName == def.achievementName);
            AchievementProgress progress;
            if (saved != null)
            {
                progress = saved;
            }
            else
            {
                // 저장 데이터에 없으면 새로 생성
                progress = new AchievementProgress
                {
                    type = def.type,
                    achievementName = def.achievementName,
                    achievementDescription = def.achievementDescription,
                    actionCount = 0,
                    requiredCount = def.requiredCount,
                    isAchieved = false,
                    isRewardClaimed = false,
                    rewardType = def.rewardType,
                    rewardValue = def.rewardValue

                };
            }
            
            if (progress.type == AchievementType.Crop)
                cropAchievements.Add(progress);
            else if (progress.type == AchievementType.Fruit)
                fruitAchievements.Add(progress);
    
            // 기존 통합 리스트에도 추가 (저장 위해 유지)
            achievementProgresses.Add(progress);
        }
    }

    // 업적 행동 카운트 증가
    public void AddAction(string achievementName)
    {
        var progress = achievementProgresses.Find(a => a.achievementName == achievementName);
        var def = achievementDefinitions.Find(d => d.achievementName == achievementName);

        if (progress != null && def != null && !progress.isAchieved)
        {
            progress.actionCount += 1;
            if (progress.actionCount >= def.requiredCount) progress.isAchieved = true;
        }
        else if (progress != null && progress.isAchieved) // 이미 달성된 업적
            Debug.LogWarning($"Achievement '{achievementName}' already achieved.");
        else // 업적 정의가 없는 경우
            Debug.LogWarning($"Achievement '{achievementName}' not found.");
        OnAchievementChanged?.Invoke(achievementName); // 업적 변경 이벤트 호출

        SaveManager.Instance.nowPlayer.achievementProgresses = AchievementManager.Instance.achievementProgresses;
    }

    // 해당 이름의 도전과제가 이미 달성되었는지 확인
    public bool IsAchievementCompleted(string achievementName)
    {
        var progress = achievementProgresses.Find(a => a.achievementName == achievementName);
        if (progress != null)
        {
            return progress.isAchieved; // isAchieved 상태를 직접 반환
        }
        // 해당 이름의 도전과제가 없으면 경고를 남기고 false 반환
        Debug.LogWarning($"확인하려는 도전과제 '{achievementName}'을(를) 찾을 수 없습니다.");
        return false;
    }

    // 보상 수령 처리
    public void ClaimReward(string achievementName, RewardType rewardType = RewardType.Default)
    {
        var progress = achievementProgresses.Find(a => a.achievementName == achievementName);

        if (progress != null && progress.isAchieved && !progress.isRewardClaimed)
        {
            progress.isRewardClaimed = true;
            switch (rewardType)
            {
                case RewardType.Gold:
                    // 골드 지급
                    GameManager.Instance.AddGold(int.Parse(progress.rewardValue));
                    break;
                case RewardType.Crop:
                    // 새싹 지급
                    GameManager.Instance.AddCropPoint(int.Parse(progress.rewardValue));
                    break;
                case RewardType.Tree:
                    // 나무 지급
                    GameManager.Instance.AddTreePoint(int.Parse(progress.rewardValue));
                    break;
                case RewardType.Character:
                    // UnlockManager에게 캐릭터 활성화를 요청
                    //UnlockManager.Instance.ActivateCharacter(progress.rewardValue, true);
                    break;
                default:
                    // 기타 (캐릭터 등)
                    // isRewardClaimed를 체크해서 캐릭터 활성화
                    break;
            }
        }
        else if (progress != null && !progress.isAchieved) // 업적이 아직 달성되지 않은 경우
            Debug.LogWarning($"Achievement '{achievementName}' not achieved yet.");
        else if (progress != null && progress.isRewardClaimed) // 이미 보상을 수령한 경우
            Debug.LogWarning($"Reward for achievement '{achievementName}' already claimed.");
        else // 업적 정의가 없는 경우
            Debug.LogWarning($"Achievement '{achievementName}' not found.");
        OnAchievementChanged?.Invoke(achievementName); // 업적 변경 이벤트 호출
        OnAchievementClaimed?.Invoke(); // 업적 보상 수령 이벤트 호출
    }

    public bool isClaimed(string achievementName)
    {
        var progress = achievementProgresses.Find(a => a.achievementName == achievementName);
        if (progress != null)
        {
            return progress.isRewardClaimed;
        }
        Debug.LogWarning($"Achievement '{achievementName}' not found.");
        return false;
    }
}