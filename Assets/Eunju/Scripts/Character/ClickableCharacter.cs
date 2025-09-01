using UnityEngine;

public class ClickableCharacter : MonoBehaviour
{
    public Transform emoteAnchor;
    public EmoteController emoteController;
    private bool isEmoteShowing = false;

    [HideInInspector]
    public CharacterController characterController;

    public CameraMover cameraMover;
    public UpgradePanelController upgradePanel;

    public float zoomSize = 7f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    private void OnMouseDown()
    {
        Debug.Log($"{name} 클릭됨"); // 클릭 이벤트 확인

        if (upgradePanel == null)
        {
            Debug.LogError("UpgradePanelController가 할당되지 않았습니다!");
            return;
        }

        if (cameraMover == null)
        {
            Debug.LogError("CameraMover가 할당되지 않았습니다!");
            return;
        }

        // 이미 다른 캐릭터 UI가 열려있으면 무시
        if (upgradePanel.IsOpen) return;

        // 카메라 줌인
        cameraMover.FocusOnTargetUntilRelease(transform, zoomSize);

        // UpgradePanel 보여주기
        // UpgradePanel 열기
        upgradePanel.Show(characterController);
        upgradePanel.cameraMover = cameraMover; // 업그레이드 창에서 Close 시 줌 해제 가능

        // Emote 처리 (선택사항)
        /*
        if (emoteController != null && emoteAnchor != null && !isEmoteShowing)
        {
            isEmoteShowing = true;
            emoteController.SpawnEmoteBubble(emoteAnchor, OnEmoteFinished);
            EmoteTracker.Instance.IncrementClickCount();
        }
        */
    }

/*    private void OnEmoteFinished()
    {
        isEmoteShowing = false;
    }*/
}
