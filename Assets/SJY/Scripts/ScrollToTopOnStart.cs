using UnityEngine;
using UnityEngine.UI;

public class ScrollToTopOnStart : MonoBehaviour
{
    public ScrollRect scrollRect;

    void Start()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 1f;
    }

    void OnEnable()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 1f;
    }
}