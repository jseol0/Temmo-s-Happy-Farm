using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(RectTransform))]
public class PlacementUI : MonoBehaviour
{
    public static PlacementUI ActiveInstance; // 현재 띄워진 UI 추적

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
    private Collider2D targetCollider;
    private Camera cam;

    // 상태
    private bool isFollowing = false;
    private Action<GameObject> onConfirm;
    private Action<GameObject> onDelete;
    private GameObject targetObject;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        cam = Camera.main;

        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            Debug.LogError("[PlacementUI] No parent Canvas found.");

        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.0f);

        if (confirmButton != null)
            confirmButton.onClick.AddListener(() => HandleConfirm());
        if (deleteButton != null)
            deleteButton.onClick.AddListener(() => HandleDelete());

        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (ActiveInstance == this)
            ActiveInstance = null;
    }

    void Update()
    {
        if (!isFollowing || target == null) return;
        UpdateUIPosition();
    }

    /// <summary>
    /// 대상 오브젝트를 따라다니도록 설정
    /// </summary>
    public void FollowTarget(Transform t)
    {
        target = t;
        targetObject = t.gameObject;
        targetCollider = t.GetComponent<Collider2D>();

        // 다른 UI가 이미 떠 있으면 닫기
        if (ActiveInstance != null && ActiveInstance != this)
            ActiveInstance.Hide();

        ActiveInstance = this;
        isFollowing = true;
        gameObject.SetActive(true);

        UpdateUIPosition();
    }

    private void UpdateUIPosition()
    {
        if (canvas == null || rect == null || target == null) return;

        Vector3 topWorldPos;

        // Collider 중심 기준으로 상단 좌표 계산
        if (targetCollider != null)
        {
            topWorldPos = targetCollider.bounds.center + Vector3.up * (targetCollider.bounds.extents.y + extraWorldOffset);
        }
        else
        {
            topWorldPos = target.position + Vector3.up * extraWorldOffset;
        }

        Camera camToUse = (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? Camera.main
            : (canvas.worldCamera ?? Camera.main);

        Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(camToUse, topWorldPos);

        RectTransform canvasRect = canvas.transform as RectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, screenPoint,
            (canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : camToUse,
            out var localPoint
        );

        rect.anchoredPosition = localPoint + pixelOffset;
    }

    public void SetupButtons(GameObject obj, Action<GameObject> onConfirm, Action<GameObject> onDelete)
    {
        targetObject = obj;
        this.onConfirm = onConfirm;
        this.onDelete = onDelete;
    }

    private void HandleConfirm()
    {
        SFXManager.Instance?.PlayClick();
        onConfirm?.Invoke(targetObject);
        Hide();
    }

    private void HandleDelete()
    {
        SFXManager.Instance?.PlayClick();
        onDelete?.Invoke(targetObject);
        Hide();
    }

    public void Hide()
    {
        isFollowing = false;
        target = null;
        gameObject.SetActive(false);

        if (ActiveInstance == this)
            ActiveInstance = null;
    }
    public Transform GetTarget() => target;
}
