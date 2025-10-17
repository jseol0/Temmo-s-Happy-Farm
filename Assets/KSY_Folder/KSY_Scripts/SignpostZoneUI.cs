using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SignpostZoneUI : MonoBehaviour
{
    [Header("Unlock")]
    [SerializeField] private int regionId;       // 이 팻말이 해금할 지역 ID
    [SerializeField] private int cost = 100;

    [Header("Popup UI")]
    [SerializeField] private GameObject popupPanel; // 비활성 시작 권장
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("Chain (optional)")]
    [Tooltip("이 지역을 해금하면 나타날 '다음 지역' 팻말 루트 오브젝트 (없으면 비워둠)")]
    [SerializeField] private GameObject nextSignpost; // 초기에는 비활성화

    void Awake()
    {
        if (popupPanel) popupPanel.SetActive(false);
        if (yesButton) yesButton.onClick.AddListener(OnClickYes);
        if (noButton) noButton.onClick.AddListener(OnClickNo);

        // 저장 상태 바뀌면 표시 갱신 (로드/삭제/해금 등)
        if (SaveManager.Instance != null)
            SaveManager.Instance.OnRegionUnlocksChanged += RefreshVisibility;

        // 첫 진입 시 현재 세이브 데이터 기준으로 표시/비표시 결정
        RefreshVisibility();
    }

    void OnDestroy()
    {
        if (yesButton) yesButton.onClick.RemoveListener(OnClickYes);
        if (noButton) noButton.onClick.RemoveListener(OnClickNo);

        if (SaveManager.Instance != null)
            SaveManager.Instance.OnRegionUnlocksChanged -= RefreshVisibility;
    }

    void RefreshVisibility()
    {
        bool unlocked = (ZoneManager.Instance != null) && ZoneManager.Instance.IsUnlocked(regionId);
        // 이 팻말은 '해금 전'에만 보여야 하므로, 해금되었으면 숨긴다.
        gameObject.SetActive(!unlocked);

        // 체인: 이미 해금된 상태로 로드되면, 다음 팻말은 보여줘야 한다.
        if (nextSignpost != null)
            nextSignpost.SetActive(unlocked);
    }

    void OnMouseDown()
    {
        if (!gameObject.activeInHierarchy) return;

        if (ZoneManager.Instance != null && ZoneManager.Instance.IsUnlocked(regionId))
        {
            OpenPopup($"이미 해금된 지역입니다. (id={regionId})");
            SFXManager.Instance?.PlayClick();
            return;
        }

        int gold = SaveManager.Instance.nowPlayer.gold;
        OpenPopup($"이 지역을 해금하시겠습니까?\n비용: {cost}G \n 보유: {gold}G");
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
        ClosePopup(); // 누르자마자 닫기

        if (ZoneManager.Instance.IsUnlocked(regionId)) return;

        int gold = SaveManager.Instance.nowPlayer.gold;
        if (gold < cost)
        {
            Debug.Log($"골드 부족: 필요 {cost}, 보유 {gold}");
            return;
        }

        // 골드 차감 → 해금 → 저장 반영
        SaveManager.Instance.nowPlayer.gold -= cost;

        ZoneManager.Instance.TryUnlock(regionId, () =>
        {
            // 화면 반영은 ZoneManager가 Reveal했고,
            // SaveManager.TryUnlockRegion 호출로 세이브 상태도 갱신됨.
            // 여기서는 체인/자기비활성만 확실히 처리
            gameObject.SetActive(false);
            if (nextSignpost != null) nextSignpost.SetActive(true);

            // 필요하면 즉시 저장
            // SaveManager.Instance.SaveData1();
        });
    }

    void OnClickNo()
    {
        SFXManager.Instance?.PlayClick();
        ClosePopup();
    }
}
