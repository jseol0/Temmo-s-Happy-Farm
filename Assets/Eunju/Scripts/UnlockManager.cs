using UnityEngine;
using System.Collections.Generic;


[System.Serializable]
public class UnlockableCharacter
{
    public string characterName;    // 도전과제의 RewardValue와 일치시킬 이름
    public GameObject characterObject;  // 씬에 있는 비활성화된 캐릭터 게임 오브젝트
}

public class UnlockManager : MonoBehaviour
{
    public static UnlockManager Instance;

    public CameraMover mainCameraMover;

    [Header("카메라 연출 설정")] 
    [Tooltip("연출이 진행될 총 시간(초)입니다.")]
    public float focusDuration = 3f;

    [Tooltip("줌인했을 때의 카메라 크기입니다. (값이 작을수록 더 많이 확대됩니다)")]
    public float zoomSize = 4f;

    // 인스펙터에서 잠금 해제할 모든 캐릭터 목록을 설정
    public List<UnlockableCharacter> unlockableCharacters = new List<UnlockableCharacter>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 게임 시작 시, 이미 달성된 도전과제가 있는지 확인하여 캐릭터를 미리 활성화
        CheckInitialUnlocks();
    }

    /// <summary>
    /// 이름을 받아와 해당하는 캐릭터를 활성화
    /// </summary>
    public void ActivateCharacter(string name)
    {
        var characterToUnlock = unlockableCharacters.Find(c => c.characterName == name);

        if (characterToUnlock != null && characterToUnlock.characterObject != null)
        {
            characterToUnlock.characterObject.SetActive(true);
            Debug.Log($"캐릭터 '{name}' 잠금 해제 및 활성화!");

            if (mainCameraMover != null)
            {
                mainCameraMover.FocusOnTarget(characterToUnlock.characterObject.transform, focusDuration, zoomSize);
            }
        }
        else
        {
            Debug.LogWarning($"활성화할 캐릭터 '{name}'을(를) 찾을 수 없습니다.");
        }
    }

    /// <summary>
    /// 게임 시작 시, 이미 보상을 받은 캐릭터들을 활성화 상태로 복구
    /// </summary>
    private void CheckInitialUnlocks()
    {
        foreach (var progress in AchievementManager.Instance.achievementProgresses)
        {
            if (progress.rewardType == RewardType.Character && progress.isRewardClaimed)
            {
                ActivateCharacter(progress.rewardValue);
            }
        }
    }
}