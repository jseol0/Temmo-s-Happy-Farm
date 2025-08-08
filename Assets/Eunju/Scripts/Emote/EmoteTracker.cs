using UnityEngine;

public class EmoteTracker : MonoBehaviour
{
    public static EmoteTracker Instance;

    [Header("캐릭터 클릭 횟수")]
    public int clickCount = 0; // 인스펙터에서 확인 가능!

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void IncrementClickCount()
    {
        clickCount++;
        PlayerPrefs.SetInt("ClickCount", clickCount);
        Debug.Log("캐릭터 클릭 횟수: " + clickCount);
    }

    public int GetClickCount()
    {
        return PlayerPrefs.GetInt("ClickCount", 0);
    }
}
