using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AchievementListGenerator : MonoBehaviour
{
    public Transform contentParent;
    public GameObject achievementPrefab;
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

        var achievementDataList = AchievementManager.Instance.achievementProgresses;
        foreach (var achievementData in achievementDataList)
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
}