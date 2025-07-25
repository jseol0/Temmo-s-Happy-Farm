using UnityEngine;

public class ClickableCharacter : MonoBehaviour
{
    public Transform emoteAnchor;
    public EmoteController emoteController;

    private bool isEmoteShowing = false;

    private void OnMouseDown()
    {
        if (emoteController != null && emoteAnchor != null && !isEmoteShowing)
        {
            isEmoteShowing = true;
            emoteController.SpawnEmoteBubble(emoteAnchor, OnEmoteFinished);
            EmoteTracker.Instance.IncrementClickCount();
        }
    }

    // Emote가 끝났을 때 호출되는 콜백
    private void OnEmoteFinished()
    {
        isEmoteShowing = false;
    }
}
