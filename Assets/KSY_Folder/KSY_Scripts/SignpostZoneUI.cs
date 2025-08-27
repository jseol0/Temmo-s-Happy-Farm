// SignpostZoneUI.cs (카메라 없는 버전에서 이어서)
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SignpostZoneUI : MonoBehaviour
{
    [Header("Unlock")]
    [SerializeField] private int regionId;     // 이 팻말이 여는 지역
    [SerializeField] private int cost = 100;

    [Header("Popup UI")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("Chain")]
    [Tooltip("이 지역을 해금하면 등장할 '다음 지역'의 팻말 루트 오브젝트")]
    [SerializeField] private GameObject nextSignpost;  // ← 다음 팻말(초기 비활성)

    void Awake()
    {
        if (popupPanel) popupPanel.SetActive(false);
        if (yesButton) yesButton.onClick.AddListener(OnClickYes);
        if (noButton) noButton.onClick.AddListener(OnClickNo);

        // 시작 시: 이미 해금됐다면 자기 자신 끄기(씬 재진입 대비)
        if (ZoneManager.Instance != null && ZoneManager.Instance.IsUnlocked(regionId))
            gameObject.SetActive(false);
    }

    void OnMouseDown()
    {
        if (ZoneManager.Instance != null && ZoneManager.Instance.IsUnlocked(regionId))
        {
            OpenPopup($"이미 해금된 지역입니다.\n(id={regionId})");
            SFXManager.Instance?.PlayClick();
            return;
        }

        int gold = SaveManager.Instance.nowPlayer.gold;
        OpenPopup($"이 지역을 해금하시겠습니까?\n비용: {cost}G   보유: {gold}G");
        SFXManager.Instance?.PlayClick();
    }

    void OpenPopup(string msg)
    {
        if (!popupPanel) return;
        if (bodyText) bodyText.text = msg;
        popupPanel.SetActive(true);
    }

    void ClosePopup()
    {
        if (!popupPanel) return;
        popupPanel.SetActive(false);
    }

    void OnClickYes()
    {
        SFXManager.Instance?.PlayClick();
        ClosePopup(); // 요청: Yes 누르면 즉시 닫기

        if (ZoneManager.Instance.IsUnlocked(regionId)) return;

        int gold = SaveManager.Instance.nowPlayer.gold;
        if (gold < cost) { Debug.Log("골드 부족"); return; }

        SaveManager.Instance.nowPlayer.gold -= cost;

        ZoneManager.Instance.TryUnlock(regionId, () =>
        {
            // 현재 팻말 숨기기
            gameObject.SetActive(false);

            // 다음 팻말 등장
            if (nextSignpost != null) nextSignpost.SetActive(true);
        });
    }

    void OnClickNo()
    {
        SFXManager.Instance?.PlayClick();
        ClosePopup();
    }
}
