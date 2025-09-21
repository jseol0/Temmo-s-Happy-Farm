using UnityEngine;

public class ClickableCharacter : MonoBehaviour
{
    [Header("이모트")]
    public EmoteController emoteController;
    private GameObject currentEmoteBubble;

    [Header("업그레이드 UI")]
    [HideInInspector]
    public CharacterController characterController;
    public CameraMover cameraMover;
    public CharacterPanelController upgradePanel;
    public float zoomSize = 7f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    public void HandleClick()
    {
        Debug.Log($"{name} 클릭됨");

        if (upgradePanel.IsOpen) return;

        cameraMover.FocusOnTargetUntilRelease(transform, zoomSize);

        upgradePanel.Show(characterController);
        upgradePanel.cameraMover = cameraMover;


        if (emoteController != null && upgradePanel.emoteAnchor != null)
        {
            // 이전 이모트가 혹시 남아있다면 안전하게 파괴
            if (currentEmoteBubble != null) Destroy(currentEmoteBubble);
            // 새로운 랜덤 이모트를 생성하고 변수에 기억해 둠
            currentEmoteBubble = emoteController.SpawnEmoteBubble(upgradePanel.emoteAnchor, characterController.characterID); ;
        }

        if (upgradePanel.closeButton != null)
        {
            upgradePanel.closeButton.onClick.RemoveAllListeners();
            upgradePanel.closeButton.onClick.AddListener(CloseUIAndEmote);
        }
        if (upgradePanel.backgroundCloseButton != null)
        {
            upgradePanel.backgroundCloseButton.onClick.RemoveAllListeners();
            upgradePanel.backgroundCloseButton.onClick.AddListener(CloseUIAndEmote);
        }
    }

    private void CloseUIAndEmote()
    {
        if (upgradePanel != null && upgradePanel.IsOpen)
        {
            // UpgradePanelController에 있는 원래 Close 함수를 호출
            upgradePanel.Close();

            // 이모트가 있다면 파괴
            if (currentEmoteBubble != null)
            {
                Destroy(currentEmoteBubble);
                currentEmoteBubble = null;
            }
        }
    }
}
