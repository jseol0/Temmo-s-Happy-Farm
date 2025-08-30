using UnityEngine;
using System.Collections.Generic;
using System.Linq;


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
    public float focusDuration = 3f;
    public float zoomSize = 7f;

    // 인스펙터에서 잠금 해제할 모든 캐릭터 목록을 설정
    public List<UnlockableCharacter> unlockableCharacters = new List<UnlockableCharacter>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 도전과제 데이터 로드가 끝난 후 실행되도록
        // SaveManager의 로드 완료 이벤트 사용
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnPlayerDataLoaded += RestoreCharactersFromAchievements;
        }
    }

    // 도전과제 데이터를 기반으로 캐릭터 활성화 상태를 복원
    private void RestoreCharactersFromAchievements(PlayerData data)
    {
        ResetAllCharacters();

        if (AchievementManager.Instance == null) return;

        foreach (var progress in AchievementManager.Instance.achievementProgresses)
        {
            if (progress.rewardType == RewardType.Character && progress.isRewardClaimed)
            {
                ActivateCharacter(progress.rewardValue);
            }
        }
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnPlayerDataLoaded -= RestoreCharactersFromAchievements;
        }
    }

    // 캐릭터 활성화
    public void ActivateCharacter(string name, bool playCameraEffect = false)
    {
        var characterToUnlock = unlockableCharacters.Find(c => c.characterName == name);

        if (characterToUnlock != null && characterToUnlock.characterObject != null)
        {
            if (!characterToUnlock.characterObject.activeSelf)
            {
                characterToUnlock.characterObject.SetActive(true);
                Debug.Log($"캐릭터 '{name}' 잠금 해제 및 활성화!");

                if (playCameraEffect && mainCameraMover != null)
                {
                    mainCameraMover.FocusOnTarget(characterToUnlock.characterObject.transform, focusDuration, zoomSize);
                }
            }
        }
        else
        {
            Debug.LogWarning($"활성화할 캐릭터 '{name}'을(를) 찾을 수 없습니다.");
        }
    }

    // 해금 캐릭터 초기화
    public void ResetAllCharacters()
    {
        Debug.Log("모든 해금 캐릭터를 초기화합니다.");
        foreach (var character in unlockableCharacters)
        {
            if (character.characterObject != null)
            {
                character.characterObject.SetActive(false);
            }
        }
    }

}