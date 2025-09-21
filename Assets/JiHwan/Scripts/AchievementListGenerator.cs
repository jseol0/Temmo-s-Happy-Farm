using System.Collections.Generic;
using System.Security.Claims;
using UnityEngine;
using UnityEngine.UI;

public class AchievementListGenerator : MonoBehaviour
{
    public Transform contentParent;
    public GameObject achievementPrefab;
    public AchievementType type; // 이 리스트가 표시할 업적 타입
    public ScrollRect scrollRect; // 인스펙터에서 연결

    [SerializeField]
    private List<GameObject> spawnedItems = new List<GameObject>();

    // 탭이 열릴 때 호출
    public void OpenTab()
    {
        Populate();
    }

    // 탭이 닫힐 때 호출
    public void CloseTab()
    {
        Clear();
    }

    public void Populate()
    {
        Debug.Log("Populating Achievement List");
        Clear();

        var achievementDataList = new List<AchievementProgress>();
        var claimedAchievementDataList = new List<AchievementProgress>();

        if (type == AchievementType.Crop) achievementDataList = AchievementManager.Instance.cropAchievements;
        else if (type == AchievementType.Fruit) achievementDataList = AchievementManager.Instance.fruitAchievements;
        else achievementDataList = AchievementManager.Instance.achievementProgresses;

        foreach (var achievementData in achievementDataList)
        {
            if (achievementData.isRewardClaimed)
            {
                claimedAchievementDataList.Add(achievementData);
                continue;
            }
            GameObject go = Instantiate(achievementPrefab, contentParent);
            go.GetComponent<AchievementUI>().SetData(achievementData);
            spawnedItems.Add(go);
        }

        foreach (var achievementData in claimedAchievementDataList)
        {
            GameObject go = Instantiate(achievementPrefab, contentParent);
            go.GetComponent<AchievementUI>().SetData(achievementData);
            spawnedItems.Add(go);
        }

        // 스크롤을 맨 위로 이동
        Canvas.ForceUpdateCanvases();
        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 1f;
    }

    public void Clear()
    {
        Debug.Log("Clearing Achievement List");
        foreach (var go in spawnedItems)
        {
            Destroy(go);
        }
        spawnedItems.Clear();
    }
    
    private void OnEnable() // 업적 변경 이벤트 구독
    {
        AchievementManager.Instance.OnAchievementClaimed += Populate;
    }
    private void OnDisable() // 업적 변경 이벤트 구독 해제
    {
        AchievementManager.Instance.OnAchievementClaimed -= Populate;
    }
}