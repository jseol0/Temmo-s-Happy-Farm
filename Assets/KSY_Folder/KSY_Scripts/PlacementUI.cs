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
    private float targetHalfHeight = 0.5f;

    void Awake()
    {
        rect = GetComponent<RectTransform>();

        // 본인에게 Canvas가 붙어 있으면 좌표 꼬임. 발견 시 비활성화/경고.
        var selfCanvas = GetComponent<Canvas>();
        if (selfCanvas != null)
        {
            Debug.LogWarning("[PlacementUI] Remove Canvas component from this object. It should be a child of a root Overlay Canvas.");
            selfCanvas.enabled = false; // 임시 안전장치
        }

        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (canvas == null) Debug.LogError("[PlacementUI] No parent Canvas found.");

        // 앵커/피벗 강제 세팅 (중앙 기준, 아래 피벗)
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.0f);
    }

    public void FollowTarget(Transform t)
    {
        target = t;
        targetHalfHeight = EstimateHalfHeight(t);
        UpdateUIPosition();
    }

    void Update()
    {
        if (target == null) return;
        UpdateUIPosition();
    }

    private void UpdateUIPosition()
    {
        if (canvas == null || rect == null || target == null) return;

        // 대상 상단 월드 좌표 계산
        Vector3 topWorldPos = target.position + Vector3.up * (EstimateHalfHeight(target) + extraWorldOffset);

        Camera cam = (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? Camera.main
            : (canvas.worldCamera != null ? canvas.worldCamera : Camera.main);

        Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, topWorldPos);

        // 기준을 "canvas.transform" (루트 Canvas RectTransform)으로 고정
        RectTransform canvasRect = canvas.transform as RectTransform;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, screenPoint, (canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : cam, out localPoint);

        rect.anchoredPosition = localPoint + pixelOffset;
    }


    private float EstimateHalfHeight(Transform t)
    {
        var rend = t.GetComponent<Renderer>();
        if (rend != null) return rend.bounds.extents.y;

        var col = t.GetComponent<Collider>();
        if (col != null) return col.bounds.extents.y;

        var sr = t.GetComponent<SpriteRenderer>();
        if (sr != null) return sr.bounds.extents.y;

        var col2d = t.GetComponent<Collider2D>();
        if (col2d != null) return col2d.bounds.extents.y;

        return 0.5f; // 없음 대비 기본값
    }

    public void SetupButtons(GameObject obj, Action<GameObject> onConfirm, Action<GameObject> onDelete)
    {
        confirmButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();
        confirmButton.onClick.AddListener(() => onConfirm?.Invoke(obj));
        deleteButton.onClick.AddListener(() => onDelete?.Invoke(obj));
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        target = null;
    }
}
