using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradePanelController : MonoBehaviour
{
    private CharacterController targetCharacter;

    [Header("공통 UI 요소")]
    public TextMeshProUGUI characterNameText;
    public Button closeButton;
    public Button backgroundCloseButton;

    [Header("업그레이드 버튼")]
    public Button upgradeWaterButton;
    public Button upgradeSpeedButton;

    [Header("확인창")]
    public GameObject confirmPanel;
    public TextMeshProUGUI confirmText;
    public Button yesButton;
    public Button noButton;

    public CameraMover cameraMover; // Close 시 줌 해제용
    public bool IsOpen { get; private set; }
    private System.Action pendingAction;

    private void Awake()
    {
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        if (backgroundCloseButton != null) backgroundCloseButton.onClick.AddListener(Close);

        if (upgradeWaterButton != null)
            upgradeWaterButton.onClick.AddListener(() =>
                ShowConfirm($"물통 크기 {targetCharacter?.maxWater} → {targetCharacter.maxWater + 3}\n소모재료: ???",
                () => targetCharacter.UpgradeMaxWater(3)));

        if (upgradeSpeedButton != null)
            upgradeSpeedButton.onClick.AddListener(() =>
                ShowConfirm($"이동 속도 {targetCharacter?.moveSpeed:F1} → {targetCharacter.moveSpeed + 0.5f:F1}\n소모재료: ???",
                () => targetCharacter.UpgradeMoveSpeed(0.5f)));

        if (yesButton != null) yesButton.onClick.AddListener(ConfirmYes);
        if (noButton != null) noButton.onClick.AddListener(() => { if (confirmPanel != null) confirmPanel.SetActive(false); });

        gameObject.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
    }

    public void Show(CharacterController character)
    {
        targetCharacter = character;
        if (characterNameText != null)
            characterNameText.text = character.gameObject.name;

        gameObject.SetActive(true);

        foreach (Transform child in transform)
            child.gameObject.SetActive(true);

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        IsOpen = true;
    }

    public void Close()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        IsOpen = false;

        // UpgradePanel 닫힐 때 카메라 줌 해제
        if (cameraMover != null)
            cameraMover.isFocusing = false;
    }

    private void ShowConfirm(string message, System.Action confirmAction)
    {
        if (confirmPanel != null) confirmPanel.SetActive(true);
        if (confirmText != null) confirmText.text = message;
        pendingAction = confirmAction;
    }

    private void ConfirmYes()
    {
        pendingAction?.Invoke();
        if (confirmPanel != null) confirmPanel.SetActive(false);
    }
}
