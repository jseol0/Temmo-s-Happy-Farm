using UnityEngine;

public class ClickableCharacter : MonoBehaviour
{
    public Transform emoteAnchor;
    public EmoteController emoteController;

    [Header("���׷��̵� UI")]
    public CharacterPanelController upgradePanel;
    public CameraMover mainCamera;
    // public float zoomDuration = 1.5f; // ī�޶� ���� �ð�
    public float zoomSize = 7f;       // ���� ũ��

    private CharacterController character;

    private bool isEmoteShowing = false;

    private void Start()
    {
        character = GetComponent<CharacterController>();

        //if (mainCamera == null) mainCamera = Camera.main.GetComponent<CameraMover>();
        //if (upgradePanel == null) upgradePanel = FindObjectOfType<UpgradePanelController>(true);
    }

    private void OnMouseDown()
    {
        OpenUpgradePanel();

        /*if (emoteController != null && emoteAnchor != null && !isEmoteShowing)
        {
            isEmoteShowing = true;
            emoteController.SpawnEmoteBubble(emoteAnchor, OnEmoteFinished);
            EmoteTracker.Instance.IncrementClickCount();
        }*/
    }

    private void OpenUpgradePanel()
    {
        if (upgradePanel != null && upgradePanel.gameObject.activeSelf) return;

        if (mainCamera != null)
        {
            mainCamera.StartFocus(transform, zoomSize);
        }

        if (upgradePanel != null && character != null)
        {
            upgradePanel.Show(character);
        }
    }

    // Emote�� ������ �� ȣ��Ǵ� �ݹ�
    private void OnEmoteFinished()
    {
        isEmoteShowing = false;
    }
}
