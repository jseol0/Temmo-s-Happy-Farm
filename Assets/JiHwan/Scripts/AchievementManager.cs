using UnityEngine;
using System.Collections.Generic;
using DG.Tweening.Core.Easing;

#region Achievement Data
// 업적 정의용 ScriptableObject (생성용)
[CreateAssetMenu(fileName = "AchievementDefinition", menuName = "Achievement/AchievementDefinition")]
public class AchievementDefinition : ScriptableObject
{
    public string achievementName;
    public string achievementDescription;
    public int requiredCount;
}

// 플레이어 진행 데이터 (저장용)
[System.Serializable]
public class AchievementProgress
{
    public string achievementName;
    public string achievementDescription;
    public int actionCount;
    public int requiredCount;
    public bool isAchieved;
    public bool isRewardClaimed;
}
#endregion

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    public List<AchievementDefinition> achievementDefinitions = new List<AchievementDefinition>(); // 업적 정의 리스트
    public List<AchievementProgress> achievementProgresses = new List<AchievementProgress>(); // 플레이어 진행 데이터 리스트
    public event System.Action<string> OnAchievementChanged; // 업적 변경 이벤트
    //public PlayerData playerData; // 플레이어 데이터 (저장용)

    private void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAchievements();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 업적 정의를 기반으로 진행 데이터 초기화
    private void LoadAchievements()
    {
        achievementDefinitions = new List<AchievementDefinition>(Resources.LoadAll<AchievementDefinition>("Achievements")); // "Achievements" 폴더에서 업적 정의 로드

        foreach (var def in AchievementManager.Instance.achievementDefinitions)
        {
            AchievementProgress saved = SaveManager.Instance.nowPlayer.achievementProgresses.Find(p => p.achievementName == def.achievementName);
            if (saved != null)
            {
                Debug.Log("0000000000000000000");
                AchievementManager.Instance.achievementProgresses.Add(saved);
            }
            else
            {
                Debug.Log("11111111111111111111");
                // 저장 데이터에 없으면 새로 생성
                AchievementManager.Instance.achievementProgresses.Add(new AchievementProgress
                {
                    achievementName = def.achievementName,
                    achievementDescription = def.achievementDescription,
                    actionCount = 0,
                    requiredCount = def.requiredCount,
                    isAchieved = false,
                    isRewardClaimed = false
                });
            }
        }

        //Debug.Log(SaveManager.Instance.nowPlayer.isSaved);

        //achievementDefinitions = new List<AchievementDefinition>(Resources.LoadAll<AchievementDefinition>("Achievements")); // "Achievements" 폴더에서 업적 정의 로드

        //// 저장 데이터 불러오기 로직 추가 예정
        ////foreach (var def in AchievementManager.Instance.achievementDefinitions)
        ////{
        ////var saved = SaveManager.Instance.nowPlayer.achievementProgresses.Find(p => p.achievementName == def.achievementName);
        //if (SaveManager.Instance.nowPlayer.isSaved)
        //{
        //    Debug.Log("!!!!!!!!!!!!!!!!!!!!!");
        //    AchievementManager.Instance.achievementProgresses = SaveManager.Instance.nowPlayer.achievementProgresses;
        //    //AchievementManager.Instance.achievementProgresses.Add(saved);
        //    //AchievementManager.Instance.achievementProgresses = SaveManager.Instance.nowPlayer.achievementProgresses;
        //}
        //else
        //        Debug.Log("@@@@@@@@@@@@@@@@@@");
        //        // 저장 데이터에 없으면 새로 생성
        //        AchievementManager.Instance.achievementProgresses.Add(new AchievementProgress
        //        {
        //            achievementName = def.achievementName,
        //            achievementDescription = def.achievementDescription,
        //            actionCount = 0,
        //            requiredCount = def.requiredCount,
        //            isAchieved = false,
        //            isRewardClaimed = false
        //        });
        //    SaveManager.Instance.nowPlayer.achievementProgresses = AchievementManager.Instance.achievementProgresses;
        //}
        ////}

        //SaveManager.Instance.nowPlayer.isSaved = false;



        //foreach (var ac in AchievementManager.Instance.achievementProgresses)
        //{
        //    Debug.Log($"Achievement Loaded: {ac.achievementName}, Count: {ac.actionCount}, Required: {ac.requiredCount}, Achieved: {ac.isAchieved}, Reward Claimed: {ac.isRewardClaimed}");
        //}
        ////if (false) // 저장 데이터가 있는 경우
        ////{
        ////    // 저장 데이터 불러오기 로직 추가 예정
        ////}
        ////else // 최초 실행 시
        ////{
        ////    achievementProgresses.Clear(); // 진행 데이터 초기화
        ////    foreach (var def in achievementDefinitions)
        ////    {
        ////        achievementProgresses.Add(new AchievementProgress
        ////        {
        ////            achievementName = def.achievementName,
        ////            achievementDescription = def.achievementDescription,
        ////            actionCount = 0,
        ////            requiredCount = def.requiredCount,
        ////            isAchieved = false,
        ////            isRewardClaimed = false
        ////        });
        ////    }
        ////}
    }

    // 업적 행동 카운트 증가
    public void AddAction(string achievementName)
    {
        var progress = achievementProgresses.Find(a => a.achievementName == achievementName);
        var def = achievementDefinitions.Find(d => d.achievementName == achievementName);

        if (progress != null && def != null && !progress.isAchieved)
        {
            progress.actionCount += 1;
            if (progress.actionCount >= def.requiredCount)
            {
                progress.isAchieved = true;
                // 업적 달성 시 추가 처리 가능
            }
        }
        else if (progress != null && progress.isAchieved) // 이미 달성된 업적
            Debug.LogWarning($"Achievement '{achievementName}' already achieved.");
        else // 업적 정의가 없는 경우
            Debug.LogWarning($"Achievement '{achievementName}' not found.");
        OnAchievementChanged?.Invoke(achievementName); // 업적 변경 이벤트 호출

        SaveManager.Instance.nowPlayer.achievementProgresses = AchievementManager.Instance.achievementProgresses;
        //playerData.achievementProgresses = AchievementManager.Instance.achievementProgresses;
    }

    // 보상 수령 처리
    public void ClaimReward(string achievementName)
    {
        var progress = achievementProgresses.Find(a => a.achievementName == achievementName);

        if (progress != null && progress.isAchieved && !progress.isRewardClaimed)
        {
            progress.isRewardClaimed = true;
            // 보상 지급 처리 가능
        }
        else if (progress != null && !progress.isAchieved) // 업적이 아직 달성되지 않은 경우
            Debug.LogWarning($"Achievement '{achievementName}' not achieved yet.");
        else if (progress != null && progress.isRewardClaimed) // 이미 보상을 수령한 경우
            Debug.LogWarning($"Reward for achievement '{achievementName}' already claimed.");
        else // 업적 정의가 없는 경우
            Debug.LogWarning($"Achievement '{achievementName}' not found.");
        OnAchievementChanged?.Invoke(achievementName); // 업적 변경 이벤트 호출
    }
}