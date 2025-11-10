using UnityEngine;
using UnityEngine.UI;

public class FarmIconDisplay : MonoBehaviour
{
    [SerializeField] private Sprite rightArrow;

    [SerializeField] private Image leftImage;
    [SerializeField] private Image centerImage;
    [SerializeField] private Image rightImage;

    private Camera cam;
    private Canvas canvas;
    private void Awake()
    {
        cam = Camera.main;
        canvas = GetComponentInParent<Canvas>();

        leftImage.gameObject.SetActive(false);
        centerImage.gameObject.SetActive(false);
        rightImage.gameObject.SetActive(false);
    }

    public void SetIcon(Vector3 worldPos, Sprite sprite)
    {
        gameObject.SetActive(true);
        SetPosition(worldPos);

        leftImage.gameObject.SetActive(false);
        rightImage.gameObject.SetActive(false);

        centerImage.gameObject.SetActive(true);
        centerImage.sprite = sprite;
    }

    public void SetIcon(Vector3 worldPos, Sprite before, Sprite after)
    {
        gameObject.SetActive(true);
        SetPosition(worldPos);

        leftImage.gameObject.SetActive(true);
        rightImage.gameObject.SetActive(true);
        centerImage.gameObject.SetActive(true);

        leftImage.sprite = before;
        centerImage.sprite = rightArrow;
        rightImage.sprite = after;
    }

    private void SetPosition(Vector3 worldPos)
    {
        if (canvas.renderMode == RenderMode.WorldSpace)
        {
            transform.position = worldPos;
        }
        else
        {
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                screenPos,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : cam,
                out Vector2 localPoint
            );
            (transform as RectTransform).anchoredPosition = localPoint;
        }
    }

    public void TurnOffIcon()
    {
        gameObject.SetActive(false);
    }
}
