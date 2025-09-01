using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradePanelController : MonoBehaviour
{
    private CharacterController targetCharacter;

    [Header("UI 패널")]
    public GameObject characterInfoPanel;
    public GameObject checkPanel;

    [Header("공통 UI 요소")]
    public TextMeshProUGUI characterNameText;
    public Button closeButton;
    public Button backgroundCloseButton;

    [Header("업그레이드 버튼")]
    public Button upgradeSpeedButton;
    public Button upgradeCarryButton;
    public Button upgradeWaterButton;

    [Header("확인창 UI 요소")]
    public TextMeshProUGUI confirmText;
    public Button yesButton;
    public Button noButton;

    public CameraMover cameraMover;
    public bool IsOpen { get; private set; }

    private System.Action pendingAction;
    private bool justOpened = false;

    private void Awake()
    {
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        if (backgroundCloseButton != null) backgroundCloseButton.onClick.AddListener(Close);
        if (noButton != null) noButton.onClick.AddListener(HideConfirmation);
        if (yesButton != null) yesButton.onClick.AddListener(ConfirmYes);

        if (upgradeWaterButton != null) upgradeWaterButton.onClick.AddListener(OnUpgradeMaxWaterClicked);
        if (upgradeSpeedButton != null) upgradeSpeedButton.onClick.AddListener(OnUpgradeMoveSpeedClicked);
        if (upgradeCarryButton != null) upgradeCarryButton.onClick.AddListener(OnUpgradeCarryCountClicked);

        gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (justOpened)
        {
            justOpened = false;
        }
    }

    public void Show(CharacterController character)
    {
        targetCharacter = character;
        if (targetCharacter == null) return;

        gameObject.SetActive(true);
        justOpened = true;

        characterInfoPanel.SetActive(true);
        checkPanel.SetActive(false);

        UpdateUI();
        IsOpen = true;
    }

    public void Close()
    {
        if (justOpened) return;

        if (cameraMover != null)
        {
            cameraMover.isFocusing = false;
        }

        gameObject.SetActive(false);
        IsOpen = false;
    }

    private void UpdateUI()
    {
        if (targetCharacter == null) return;

        characterNameText.text = targetCharacter.gameObject.name;

        if (upgradeWaterButton != null)
        {
            // ▼▼▼ [수정된 부분] ▼▼▼
            // 버튼(upgradeWaterButton)의 부모(transform.parent) 게임오브젝트를
            // 캐릭터의 canUseWater 능력에 따라 껐다 켭니다.
            upgradeWaterButton.transform.parent.gameObject.SetActive(targetCharacter.canUseWater);
        }
    }

    public void OnUpgradeMaxWaterClicked()
    {
        int cost = 0; // 테스트 비용
        if (SaveManager.Instance.nowPlayer.gold >= cost)
        {
            string message = $"물통 크기를 {targetCharacter.maxWater} → {targetCharacter.maxWater + 3} 로 업그레이드 하시겠습니까?\n(비용: {cost} 골드)";
            ShowConfirmation(message, () => {
                GameManager.Instance.SpendGold(cost);
                targetCharacter.UpgradeMaxWater(3);
                // UpdateUI(); // 확인창에서 '예'를 누르면 창이 닫히므로, 굳이 호출할 필요 없음
            });
        }
        else { Debug.Log("골드가 부족합니다."); }
    }

    // --- ▼▼▼ [구현된 부분] ▼▼▼ ---

    public void OnUpgradeMoveSpeedClicked()
    {
        int cost = 0; // 테스트 비용
        float currentSpeed = targetCharacter.moveSpeed;
        float upgradeAmount = 0.2f; // 한번에 오르는 수치

        if (SaveManager.Instance.nowPlayer.gold >= cost)
        {
            string message = $"이동 속도를 {currentSpeed:F1} → {currentSpeed + upgradeAmount:F1} 로 업그레이드 하시겠습니까?\n(비용: {cost} 골드)";
            ShowConfirmation(message, () => {
                GameManager.Instance.SpendGold(cost);
                targetCharacter.UpgradeMoveSpeed(upgradeAmount);
            });
        }
        else { Debug.Log("골드가 부족합니다."); }
    }

    public void OnUpgradeCarryCountClicked()
    {
        int cost = 0; // 테스트 비용
        int currentCarry = targetCharacter.maxCarryCount;
        int upgradeAmount = 1; // 한번에 오르는 수치

        if (SaveManager.Instance.nowPlayer.gold >= cost)
        {
            string message = $"운반 개수를 {currentCarry} → {currentCarry + upgradeAmount} 로 업그레이드 하시겠습니까?\n(비용: {cost} 골드)";
            ShowConfirmation(message, () => {
                GameManager.Instance.SpendGold(cost);
                targetCharacter.UpgradeCarryCount(upgradeAmount);
            });
        }
        else { Debug.Log("골드가 부족합니다."); }
    }

    // --- ▲▲▲ [여기까지] ▲▲▲ ---

    private void ShowConfirmation(string message, System.Action onConfirm)
    {
        confirmText.text = message;
        pendingAction = onConfirm;
        checkPanel.SetActive(true);
    }

    private void HideConfirmation()
    {
        checkPanel.SetActive(false);
    }

    private void ConfirmYes()
    {
        pendingAction?.Invoke();
        HideConfirmation();
    }
}