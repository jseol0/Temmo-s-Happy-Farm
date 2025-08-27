using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 캐릭터 상세 패널 UI + 스탯 게이지 UI를 관리하는 컨트롤러
/// </summary>
public class CharacterPanelController : MonoBehaviour
{
    private CharacterController targetCharacter;

    [Header("기본 UI 구성요소")]
    public TextMeshProUGUI characterNameText;
    public Button closeButton;

    [Header("업그레이드 확인창")]
    public GameObject confirmationPanel;
    public TextMeshProUGUI confirmationText;
    public Button yesButton;
    public Button noButton;

    /// <summary>확인창에서 '예'를 눌렀을 때 실행할 액션</summary>
    private System.Action onConfirmAction;

    /// <summary>UI가 막 열렸는지 여부 (열자마자 닫히는 것을 방지)</summary>
    private bool justOpened = false;

    [System.Serializable]
    public class StatGauge
    {
        public string statName;        // "물통", "속도" 등
        public GameObject panel;       // 게이지 패널(부모 오브젝트)
        [HideInInspector] public Image[] slots; // 자식 칸 이미지들
        [HideInInspector] public int level = 0; // 현재 업그레이드 단계
    }

    [Header("스탯 게이지 UI")]
    public StatGauge[] statGauges;   // 물통/속도 등 스탯별 게이지
    public Sprite gaugeOnSprite;     // 켜진 칸
    public Sprite gaugeOffSprite;    // 꺼진 칸

    private void Awake()
    {
        // 버튼 이벤트 연결
        closeButton.onClick.AddListener(Hide);
        noButton.onClick.AddListener(HideConfirmation);
        yesButton.onClick.AddListener(() => {
            onConfirmAction?.Invoke();
            Hide();
        });

        // 각 패널 자식 Image 가져오기
        foreach (var stat in statGauges)
        {
            if (stat.panel != null)
            {
                stat.slots = stat.panel.GetComponentsInChildren<Image>(includeInactive: true);
            }
        }

        // 시작 시 UI 비활성화
        gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (justOpened)
            justOpened = false;
    }

    /// <summary>
    /// UI 표시 및 대상 캐릭터 지정
    /// </summary>
    public void Show(CharacterController character)
    {
        targetCharacter = character;
        if (targetCharacter == null) return;

        gameObject.SetActive(true);
        justOpened = true;
        confirmationPanel.SetActive(false);

        if (statGauges[0].panel != null) statGauges[0].panel.SetActive(true);
        //if (statGauges[1].panel != null) statGauges[1].panel.SetActive(true);

        UpdateUI();
    }

    /// <summary>
    /// UI 닫기
    /// </summary>
    public void Hide()
    {
        if (justOpened) return;

        if (Camera.main != null && Camera.main.GetComponent<CameraMover>() != null)
        {
            Camera.main.GetComponent<CameraMover>().EndFocus();
        }

        gameObject.SetActive(false);
        HideConfirmation();
    }

    /// <summary>
    /// UI 갱신 (텍스트 + 게이지)
    /// </summary>
    private void UpdateUI()
    {
        // 텍스트 갱신
        characterNameText.text = targetCharacter.gameObject.name;

        // 게이지 UI 갱신
        // maxWater → 게이지 레벨 변환
        int waterLevel = Mathf.Clamp((targetCharacter.maxWater - 5) / 3, 0, statGauges[0].slots.Length);
        SetStatLevel(0, waterLevel); // 0번 인덱스를 물 저장량 게이지라고 가정
        RefreshAllGaugeUI();
    }

    /// <summary>
    /// 스탯 업그레이드 버튼 (물 저장량)
    /// </summary>
    public void OnUpgradeMaxWaterClicked()
    {
        int cost = 1;
        if (SaveManager.Instance.nowPlayer.gold >= cost)
        {
            string message =
                $"물 저장량 {targetCharacter.maxWater} → {targetCharacter.maxWater + 3}\n\n" +
                $"(소모 골드: {cost}개)";

            ShowConfirmation(message, () => {
                GameManager.Instance.SpendGold(cost);
                targetCharacter.UpgradeMaxWater(3);

                UpdateUI();
            });
        }
        else
        {
            Debug.LogError($"골드 부족! 현재 골드: {SaveManager.Instance.nowPlayer.gold}");
        }
    }

    // ============ 게이지 관리 ============

    /// <summary>
    /// 특정 스탯 레벨 설정 후 UI 반영
    /// </summary>
    private void SetStatLevel(int statIndex, int newLevel)
    {
        if (statIndex < 0 || statIndex >= statGauges.Length) return;

        var stat = statGauges[statIndex];
        stat.level = Mathf.Clamp(newLevel, 0, stat.slots.Length);
        UpdateGaugeUI(stat);
    }

    /// <summary>
    /// 특정 스탯 게이지 UI 갱신
    /// </summary>
    private void UpdateGaugeUI(StatGauge stat)
    {
        for (int i = 0; i < stat.slots.Length; i++)
        {
            stat.slots[i].sprite = (i < stat.level) ? gaugeOnSprite : gaugeOffSprite;
        }
    }

    /// <summary>
    /// 모든 게이지 UI 갱신
    /// </summary>
    private void RefreshAllGaugeUI()
    {
        foreach (var stat in statGauges)
        {
            UpdateGaugeUI(stat);
        }
    }

    // ============ 확인창 관리 ============
    private void ShowConfirmation(string message, System.Action onConfirm)
    {
        confirmationText.text = message;
        onConfirmAction = onConfirm;
        confirmationPanel.SetActive(true);
    }

    private void HideConfirmation()
    {
        confirmationPanel.SetActive(false);
    }
}
