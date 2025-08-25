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

    [Header("업그레이드 슬롯 (부모 오브젝트)")]
    public GameObject waterUpgradeSlot;
    public GameObject speedUpgradeSlot;

    [Header("물통 크기 UI")]
    public TextMeshProUGUI maxWaterText;

    [Header("이동 속도 UI")]
    public TextMeshProUGUI moveSpeedText;

    [Header("업그레이드 확인 창")]
    public GameObject confirmationPanel;
    public TextMeshProUGUI confirmationText;
    public Button yesButton;
    public Button noButton;

    private System.Action onConfirmAction;

    private bool justOpened = false;

    private void Awake()
    {
        closeButton.onClick.AddListener(Hide);
        backgroundCloseButton.onClick.AddListener(Hide);
        noButton.onClick.AddListener(HideConfirmation);
        yesButton.onClick.AddListener(() => {
            onConfirmAction?.Invoke();
            Hide();
        });

        gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (justOpened)
        {
            justOpened = false;
        }
    }

    /// <summary>
    /// UI를 표시하고 특정 캐릭터의 정보로 업데이트
    /// </summary>
    public void Show(CharacterController character)
    {
        targetCharacter = character;
        if (targetCharacter == null) return;

        gameObject.SetActive(true);
        justOpened = true; // UI가 방금
        confirmationPanel.SetActive(false);

        // 캐릭터 구분 없이 모든 슬롯을 항상 활성화
        if (waterUpgradeSlot != null) waterUpgradeSlot.SetActive(true);
        if (speedUpgradeSlot != null) speedUpgradeSlot.SetActive(true);

        UpdateUI();
    }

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

    private void UpdateUI()
    {
        characterNameText.text = targetCharacter.gameObject.name;
        maxWaterText.text = $"물통 크기: {targetCharacter.maxWater}";
        moveSpeedText.text = $"이동 속도: {targetCharacter.moveSpeed}";
    }

    public void OnUpgradeMaxWaterClicked()
    {
        int cost = 1; // 예시 비용
        if (SaveManager.Instance.nowPlayer.gold >= cost)
        {
            string message = $"물통 크기를 {targetCharacter.maxWater} -> {targetCharacter.maxWater + 3} \n\n(소모 재료: {cost} 골드)";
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

    // 이동 속도 업그레이드 함수 (OnUpgradeMoveSpeedClicked) ...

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