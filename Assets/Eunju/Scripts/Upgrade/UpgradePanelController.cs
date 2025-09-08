using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UpgradePanelController : MonoBehaviour
{
    private CharacterController targetCharacter;

    [Header("UI 패널")]
    public GameObject characterInfoPanel;
    public GameObject checkPanel;
    public Transform emoteAnchor;

    [Header("공통 UI 요소")]
    public TMP_InputField characterNameInput;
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

        if (characterInfoPanel != null) characterInfoPanel.SetActive(false);
        if (checkPanel != null) checkPanel.SetActive(false);
        if (backgroundCloseButton != null) backgroundCloseButton.gameObject.SetActive(false);
        if (emoteAnchor != null) emoteAnchor.transform.parent.gameObject.SetActive(false);

        if (characterNameInput != null)
        {
            // onSelect와 onDeselect를 사용하지 않고, 오직 onEndEdit만 사용합니다.
            characterNameInput.onEndEdit.AddListener(OnNameChanged);

            // 🔻 InputField가 선택되었을 때 GameManager에 알림
            characterNameInput.onSelect.AddListener((_) => {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetUIInputState(true);
                }
            });

            // 🔻 InputField 선택이 해제되었을 때 GameManager에 알림
            characterNameInput.onDeselect.AddListener((_) => {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetUIInputState(false);
                }
            });
        }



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

        justOpened = true;

        characterInfoPanel.SetActive(true);
        checkPanel.SetActive(false);
        emoteAnchor.transform.parent.gameObject.SetActive(true);

        // 배경 닫기 버튼
        StartCoroutine(ActivateBackgroundButtonDelayed());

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

        StopAllCoroutines();

        characterInfoPanel.SetActive(false);
        backgroundCloseButton.gameObject.SetActive(false);
        checkPanel.SetActive(false);

        emoteAnchor.transform.parent.gameObject.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetUIInputState(false);
        }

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

        characterNameInput.text = targetCharacter.name;

        if (upgradeWaterButton != null)
        {
            upgradeWaterButton.transform.parent.gameObject.SetActive(targetCharacter.canUseWater);
        }
    }

    private void OnNameChanged(string newName)
    {
        if (targetCharacter != null)
        {
            Debug.Log($"캐릭터 이름 변경: '{targetCharacter.name}' -> '{newName}'");
            // 입력된 최종 텍스트로 캐릭터의 이름을 즉시 변경합니다.
            targetCharacter.name = newName;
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
            });
        }
        else { Debug.Log("골드가 부족합니다."); }
    }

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
        int cost = 10; // 테스트 비용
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