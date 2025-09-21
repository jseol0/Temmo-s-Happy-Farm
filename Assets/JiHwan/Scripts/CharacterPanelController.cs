using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CharacterPanelController : MonoBehaviour
{
    private CharacterController targetCharacter;

    [Header("UI 그룹")]
    public GameObject characterInfoPanel;
    public GameObject checkPanel;
    public Transform emoteAnchor;

    [Header("캐릭터 UI 요소")]
    public TMP_InputField characterNameInput;
    public Button closeButton, backgroundCloseButton;

    [Header("업그레이드 버튼")]
    public Button[] upgradeButtons; // 0:속도, 1:운반, 2:물통

    [Header("확인창 UI 요소")]
    public TextMeshProUGUI confirmText;
    public Button yesButton, noButton;

    public CameraMover cameraMover;
    public bool IsOpen { get; private set; }

    private System.Action pendingAction;
    private bool justOpened = false;

    [System.Serializable]
    public class StatGauge
    {
        public string statName;
        public GameObject panel;
        [HideInInspector] public Image[] slots;
        [HideInInspector] public int level = 0;
        public int maxLevel = 4;
        public int upgradeCost = 10;
        public TextMeshProUGUI costText;
    }

    [Header("스탯 게이지 UI")]
    public StatGauge[] statGauges;
    public Sprite gaugeOnSprite, gaugeOffSprite;

    private void Awake()
    {
        if (closeButton) closeButton.onClick.AddListener(Close);
        if (backgroundCloseButton) backgroundCloseButton.onClick.AddListener(Close);
        if (noButton) noButton.onClick.AddListener(HideConfirmation);
        if (yesButton) yesButton.onClick.AddListener(ConfirmYes);

        // 업그레이드 버튼 통합 이벤트 연결
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            int idx = i;
            if (upgradeButtons[idx] != null)
                upgradeButtons[idx].onClick.AddListener(() => OnUpgradeClicked(idx));
        }

        if (characterInfoPanel) characterInfoPanel.SetActive(false);
        if (checkPanel) checkPanel.SetActive(false);
        if (backgroundCloseButton) backgroundCloseButton.gameObject.SetActive(false);
        if (emoteAnchor) emoteAnchor.transform.parent.gameObject.SetActive(false);

        if (characterNameInput != null)
        {
            characterNameInput.onEndEdit.AddListener(OnNameChanged);
            characterNameInput.onSelect.AddListener(_ => GameManager.Instance?.SetUIInputState(true));
            characterNameInput.onDeselect.AddListener(_ => GameManager.Instance?.SetUIInputState(false));
        }

        foreach (var stat in statGauges)
        {
            if (stat.panel != null)
                stat.slots = stat.panel.GetComponentsInChildren<Image>(includeInactive: true);
            if (stat.costText != null)
                stat.costText.text = $"{stat.upgradeCost}P";
        }
    }

    private void LateUpdate()
    {
        if (justOpened) justOpened = false;
    }

    public void Show(CharacterController character)
    {
        targetCharacter = character;
        if (targetCharacter == null) return;
        justOpened = true;
        characterInfoPanel.SetActive(true);
        checkPanel.SetActive(false);
        emoteAnchor.transform.parent.gameObject.SetActive(true);
        StartCoroutine(ActivateBackgroundButtonDelayed());
        UpdateUI();
        IsOpen = true;
    }

    public void Close()
    {
        if (justOpened) return;
        if (cameraMover != null) cameraMover.isFocusing = false;
        StopAllCoroutines();
        characterInfoPanel.SetActive(false);
        backgroundCloseButton.gameObject.SetActive(false);
        checkPanel.SetActive(false);
        emoteAnchor.transform.parent.gameObject.SetActive(false);
        GameManager.Instance?.SetUIInputState(false);
        IsOpen = false;
    }

    private IEnumerator ActivateBackgroundButtonDelayed()
    {
        backgroundCloseButton.gameObject.SetActive(false);
        yield return null;
        backgroundCloseButton.gameObject.SetActive(true);
    }

    private void UpdateUI()
    {
        if (targetCharacter == null) return;

        // 이름 로드 수정 (gameObject.name -> name)
        characterNameInput.text = targetCharacter.name;

        if (upgradeButtons.Length > 2 && upgradeButtons[2] != null)
            upgradeButtons[2].transform.parent.gameObject.SetActive(targetCharacter.canUseWater);

        // StatGauge UI 갱신
        if (statGauges != null && statGauges.Length > 0)
        {
            if (statGauges.Length > 0)
                SetStatLevel(0, targetCharacter.speedLevel); // 속도
            if (statGauges.Length > 1)
                SetStatLevel(1, targetCharacter.carryLevel); // 운반
            if (statGauges.Length > 2)
                SetStatLevel(2, targetCharacter.waterLevel); // 물통
            RefreshAllGaugeUI();
        }

        // 업그레이드 버튼 활성화/비활성화
        for (int i = 0; i < statGauges.Length && i < upgradeButtons.Length; i++)
            if (upgradeButtons[i] != null)
                upgradeButtons[i].interactable = statGauges[i].level < statGauges[i].maxLevel;
    }

    private void OnNameChanged(string newName)
    {
        if (targetCharacter != null)
            targetCharacter.name = newName; // 스크립트의 name 변수(저장됨)에 할당
    }

    // ====== 업그레이드 버튼 통합 ======
    private void OnUpgradeClicked(int statIdx)
    {
        if (statIdx < 0 || statIdx >= statGauges.Length) return;

        var stat = statGauges[statIdx];

        int currentLevel = 0;
        switch (statIdx)
        {
            case 0: currentLevel = targetCharacter.speedLevel; break;
            case 1: currentLevel = targetCharacter.carryLevel; break;
            case 2: currentLevel = targetCharacter.waterLevel; break;
        }

        if (currentLevel >= stat.maxLevel)
        {
            Debug.Log("최대 업그레이드 단계입니다.");
            return;
        }

        int cost = stat.upgradeCost;
        if (SaveManager.Instance.nowPlayer.characterPoint < cost)
        {
            Debug.Log("캐릭터 포인트가 부족합니다.");
            return;
        }

        string statName = stat.statName;
        string before = "", after = "";
        System.Action upgradeAction = null;

        switch (statIdx)
        {
            case 0: // 속도
                before = $"{targetCharacter.moveSpeed:F1}";
                after = $"{targetCharacter.moveSpeed + 0.2f:F1}";
                upgradeAction = () => targetCharacter.UpgradeMoveSpeed(0.2f);
                break;
            case 1: // 운반
                before = $"{targetCharacter.maxCarryCount}";
                after = $"{targetCharacter.maxCarryCount + 1}";
                upgradeAction = () => targetCharacter.UpgradeCarryCount(1);
                break;
            case 2: // 물통
                before = $"{targetCharacter.maxWater}";
                after = $"{targetCharacter.maxWater + 3}";
                upgradeAction = () => targetCharacter.UpgradeMaxWater(3);
                break;
        }

        string message = $"{statName}을(를) {before} → {after}로 업그레이드 하시겠습니까?\n(비용: {cost} 포인트)";
        ShowConfirmation(message, () =>
        {
            GameManager.Instance.SpendCharacterPoint(cost);
            upgradeAction?.Invoke();
            UpdateUI();
        });
    }

    // ====== StatGauge 관리 ======
    private void SetStatLevel(int statIndex, int newLevel)
    {
        if (statIndex < 0 || statIndex >= statGauges.Length) return;
        var stat = statGauges[statIndex];
        stat.level = Mathf.Clamp(newLevel, 0, stat.maxLevel);
        UpdateGaugeUI(stat);
    }

    private void UpdateGaugeUI(StatGauge stat)
    {
        for (int i = 0; i < stat.slots.Length; i++)
            stat.slots[i].sprite = (i < stat.level) ? gaugeOnSprite : gaugeOffSprite;
    }

    private void RefreshAllGaugeUI()
    {
        foreach (var stat in statGauges)
            UpdateGaugeUI(stat);
    }

    // ====== 확인창 관리 ======
    private void ShowConfirmation(string message, System.Action onConfirm)
    {
        confirmText.text = message;
        pendingAction = onConfirm;
        checkPanel.SetActive(true);
    }

    private void HideConfirmation() => checkPanel.SetActive(false);

    private void ConfirmYes()
    {
        pendingAction?.Invoke();
        HideConfirmation();
    }
}