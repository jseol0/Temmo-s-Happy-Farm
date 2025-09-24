using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(RectTransform))]
public class PlacementUI : MonoBehaviour
{
    [Header("Buttons")]
    public Button confirmButton;
    public Button deleteButton;

    [Header("References")]
    [SerializeField] private Canvas canvas; // 비워두면 부모에서 자동 탐색

    [Header("Offsets")]
    [Tooltip("오브젝트 상단에서 추가로 띄울 월드 오프셋")]
    [SerializeField] private float extraWorldOffset = 0.1f;
    [Tooltip("캔버스 로컬 기준 픽셀 오프셋 (위로 +)")]
    [SerializeField] private Vector2 pixelOffset = new Vector2(0f, 14f);

    private Transform target;
    private RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();

        var selfCanvas = GetComponent<Canvas>();
        if (selfCanvas != null) selfCanvas.enabled = false;

        if (!canvas) canvas = GetComponentInParent<Canvas>();
        if (!canvas) Debug.LogError("[PlacementUI] No parent Canvas found.");

        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.0f);
    }

    public void FollowTarget(Transform t)
    {
        Hide(); // 다른 오브젝트에 표시되고있는중에 변경할때 숨김처리 거치고 타겟 변경
        target = t;
        gameObject.SetActive(true);
        UpdateUIPosition();
    }

    void Update()
    {
        // 타겟이 파괴/비활성화되면 자동으로 숨김
        if (target == null || !target.gameObject || !target.gameObject.activeInHierarchy)
        {
            Hide();
            return;
        }
        UpdateUIPosition();
    }

    private void UpdateUIPosition()
    {
        if (!canvas || !rect || !target) return;

        float halfH = EstimateHalfHeight(target);
        Vector3 topWorldPos = target.position + Vector3.up * (halfH + extraWorldOffset);

        Camera cam = (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? Camera.main
            : (canvas.worldCamera != null ? canvas.worldCamera : Camera.main);

        Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, topWorldPos);

        RectTransform canvasRect = canvas.transform as RectTransform;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, screenPoint,
            (canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : cam,
            out localPoint
        );

        rect.anchoredPosition = localPoint + pixelOffset;
    }

    private float EstimateHalfHeight(Transform t)
    {
        var sr = t.GetComponent<SpriteRenderer>();
        if (sr) return sr.bounds.extents.y;

        var col2d = t.GetComponent<Collider2D>();
        if (col2d) return col2d.bounds.extents.y;

        var rend = t.GetComponent<Renderer>();
        if (rend) return rend.bounds.extents.y;

        var col = t.GetComponent<Collider>();
        if (col) return col.bounds.extents.y;

        return 0.5f;
    }

    public void SetupButtons(GameObject obj, Action<GameObject> onConfirm, Action<GameObject> onDelete)
    {
        confirmButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();

        if (onConfirm != null) confirmButton.onClick.AddListener(() => onConfirm(obj));
        if (onDelete != null) deleteButton.onClick.AddListener(() => onDelete(obj));
    }

    public void Hide()
    {
        if(target && target.gameObject.TryGetComponent<BuildingEntity>(out var building))
        {
            building.OnPlacementUIHide();
        }

        target = null;
        gameObject.SetActive(false);
    }

    public Transform GetTarget() => target;
}
