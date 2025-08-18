using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SignpostZoneUI : MonoBehaviour
{
    [Header("Unlock")]
    [SerializeField] private int regionId; // 문자열 말고 int
    [SerializeField] private int cost = 100;

    [Header("Popup UI")]
    [SerializeField] private GameObject popupPanel; // 비활성 시작 권장
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    bool isOpen;

    void Awake()
    {
        if (popupPanel) popupPanel.SetActive(false);
        if (yesButton) yesButton.onClick.AddListener(OnClickYes);
        if (noButton) noButton.onClick.AddListener(OnClickNo);
    }

    void OnDestroy()
    {
        if (yesButton) yesButton.onClick.RemoveListener(OnClickYes);
        if (noButton) noButton.onClick.RemoveListener(OnClickNo);
    }

   
    void OnMouseDown()
    {
        // 이미 해금된 경우 메시지만
        if (ZoneManager.Instance != null && ZoneManager.Instance.IsUnlocked(regionId))
        {
            OpenPopup($"이미 해금된 지역입니다.\n({regionId})");
            SFXManager.Instance?.PlayClick();
            return;
        }
        bool isOpen = ZoneManager.Instance.IsUnlocked(regionId);
        Debug.Log($"[Signpost] regionId={regionId}, IsUnlocked={isOpen}");
        int gold = SaveManager.Instance.nowPlayer.gold;
        OpenPopup($"이 지역을 해금하시겠습니까?\n비용: {cost}G   보유: {gold}G");
        SFXManager.Instance?.PlayClick();
    }

    void OpenPopup(string msg)
    {
        if (!popupPanel) return;
        if (bodyText) bodyText.text = msg;
        popupPanel.SetActive(true);
        isOpen = true;
    }

    void ClosePopup()
    {
        if (!popupPanel) return;
        popupPanel.SetActive(false);
        isOpen = false;
    }

    void OnClickYes()
    {
        SFXManager.Instance?.PlayClick();

        // 누르자마자 닫기 (요청사항 반영)
        ClosePopup();

        // 이미 해금 체크
        if (ZoneManager.Instance != null && ZoneManager.Instance.IsUnlocked(regionId))
            return;

        // 골드 체크
        int gold = SaveManager.Instance.nowPlayer.gold;
        if (gold < cost)
        {
            // 필요하면 여기서 토스트/알림만 띄우고 종료
            Debug.Log($"골드 부족: 필요 {cost}, 보유 {gold}");
            return;
        }

        // 골드 차감
        SaveManager.Instance.nowPlayer.gold -= cost;

        // 카메라 연출 없이 즉시 해금
        ZoneManager.Instance.TryUnlock(regionId, () =>
        {
            // 완료 콜백 (이미 닫혔으므로 추가 처리만 필요하면 작성)
            // 예: SFXManager.Instance?.PlayClick();
        });
    }

    void OnClickNo()
    {
        SFXManager.Instance?.PlayClick();
        ClosePopup();
    }
}
