using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AchievementListGenerator : MonoBehaviour
{
    public Transform contentParent;
    public GameObject achievementPrefab;
    public ScrollRect scrollRect; // 인스펙터에서 연결
    private List<AchievementProgress> achievementDataList;

    private bool isPopulated = false;

    void Start()
    {
        //achievementDataList = AchievementManager.Instance.achievementProgresses;
        achievementDataList = SaveManager.Instance.nowPlayer.achievementProgresses;
        if (!isPopulated)
        {
            Populate();
            isPopulated = true;
        }
    }

    public void Populate()
    {
        foreach (var achievementData in achievementDataList)
        {
            GameObject go = Instantiate(achievementPrefab, contentParent);
            go.GetComponent<AchievementUI>().SetData(achievementData);

            // 스크롤을 맨 위로 이동
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
                scrollRect.verticalNormalizedPosition = 1f;
        }
    }
}
