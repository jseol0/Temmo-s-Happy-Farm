using UnityEngine;

public class PlaceableObjectSaveData { }

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(DraggableObject))]
public class PlaceableObject : MonoBehaviour, ISaveable, IDynamicSpawned
{
    [Header("Overlap Check")]
    [SerializeField] private LayerMask placeableMask;
    [SerializeField] private Vector2 overlapBoxSize = new Vector2(0.9f, 0.9f);
    [SerializeField] private Vector2 overlapBoxOffset = Vector2.zero;

    [Header("Visual")]
    [SerializeField] private Color invalidColor = new Color(1f, 0.55f, 0.55f, 1f);

    [Header("Placement UI")]
    [SerializeField] private PlacementUI placementUI;

    [Header("Behavior")]
    [Tooltip("확인 버튼을 눌렀을 때 드래그를 잠글지 여부")]
    [SerializeField] private bool lockOnConfirm = false; // 기본값: 확정해도 계속 드래그 가능

    private Collider2D selfCol;
    private SpriteRenderer sr;
    private Color normalColor;
    private Vector3 lastValidPos;
    private DraggableObject drag;

    private string UniqueID = "";
    [SerializeField] private string prefabName;

    void Awake()
    {
        selfCol = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr) normalColor = sr.color;

        drag = GetComponent<DraggableObject>();
        drag.OnDragStart += HandleDragStart;
        drag.OnDragEnd += HandleDragEnd;

        if (!placementUI)
            placementUI = Object.FindFirstObjectByType<PlacementUI>(FindObjectsInactive.Include);

        lastValidPos = transform.position;
    }

    void OnDestroy()
    {
        if (drag != null)
        {
            drag.OnDragStart -= HandleDragStart;
            drag.OnDragEnd -= HandleDragEnd;
        }
    }

    void Update()
    {
        // 드래그 중 겹침 피드백
        if (IsOverlapping())
        {
            SetInvalid(true);
        }
        else
        {
            SetInvalid(false);
            lastValidPos = transform.position;
        }
    }

    void HandleDragStart()
    {
        if (placementUI) placementUI.gameObject.SetActive(false);
    }

    void HandleDragEnd()
    {
        // 겹치면 마지막 유효 위치로 복원
        if (IsOverlapping())
        {
            transform.position = lastValidPos;
            SetInvalid(false);
        }

        // 드래그 종료 후 UI 표시
        if (placementUI)
        {
            placementUI.gameObject.SetActive(true);
            placementUI.FollowTarget(transform);
            placementUI.SetupButtons(
                gameObject,
                onConfirm: _ => ConfirmPlacement(),
                onDelete: go => DeleteSelf(go)
            );
        }
    }

    void ConfirmPlacement()
    {
        // 옵션: 확정 시 드래그 잠금. 기본은 잠그지 않음.
        if (lockOnConfirm && drag != null)
            drag.DragLocked = true;
        else if (drag != null)
            drag.DragLocked = false; // 안전하게 해제 보장

        SetInvalid(false);
        placementUI?.Hide();
    }

    void DeleteSelf(GameObject go)
    {
        placementUI?.Hide();
        Destroy(go);
    }

    bool IsOverlapping()
    {
        if (placeableMask == 0) return false;
        Vector2 center = (Vector2)transform.position + overlapBoxOffset;
        var hits = Physics2D.OverlapBoxAll(center, overlapBoxSize, 0f, placeableMask);
        foreach (var h in hits)
        {
            if (h && h != selfCol) return true;
        }
        return false;
    }

    void SetInvalid(bool invalid)
    {
        if (sr) sr.color = invalid ? invalidColor : normalColor;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector2 c = (Vector2)transform.position + overlapBoxOffset;
        Gizmos.DrawWireCube(c, overlapBoxSize);
    }

    // 저장/복원
    public string GetUniqueID() => UniqueID;
    public object CaptureState() => new PlaceableObjectSaveData();
    public void RestoreState(object state) { }
    public string GetPrefabName() => prefabName;
    public void SetUniqueID(string id) => UniqueID = id;

    // 외부에서 필요 시 확정 시 잠금 여부를 바꾸고 싶을 때 사용
    public void SetLockOnConfirm(bool value) => lockOnConfirm = value;
}
