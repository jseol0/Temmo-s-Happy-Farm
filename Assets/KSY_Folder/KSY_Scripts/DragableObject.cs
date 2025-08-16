using UnityEngine;
using System; // ★ 이벤트(Action)용

[RequireComponent(typeof(Collider2D))]
public class DraggableObject : MonoBehaviour
{
    [Header("Drag")]
    [SerializeField] private float longPressThreshold = 0.15f;
    [SerializeField] private float gridSize = 1f;
    [SerializeField] private float zDepthFallback = 5f;

    // ★ PlaceableObject 등에서 구독할 이벤트
    public event Action OnDragStart;
    public event Action OnDragEnd;

    public bool DragLocked { get; set; } = false; // 확정 후에도 계속 드래그할 거면 false 유지

    private bool isDragging;
    private bool isLongPressed;
    private float pressStartTime;
    private Vector3 offsetWorld;
    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void OnMouseDown()
    {
        if (DragLocked) return;

        pressStartTime = Time.time;
        Vector3 mouse = GetMouseWorldPosition();
        offsetWorld = transform.position - mouse;

        isDragging = true;
        isLongPressed = false;
    }

    void OnMouseDrag()
    {
        if (DragLocked || !isDragging) return;

        // ★ 롱프레스 임계 도달 순간에 드래그 시작 이벤트 발행
        if (!isLongPressed && Time.time - pressStartTime >= longPressThreshold)
        {
            isLongPressed = true;
            OnDragStart?.Invoke();
        }
    }

    void OnMouseUp()
    {
        if (DragLocked) return;

        if (isDragging)
        {
            isDragging = false;

            // ★ 드래그 종료 이벤트 발행 (롱프레스 여부와 무관하게 종료 알림)
            OnDragEnd?.Invoke();

            isLongPressed = false;
        }
    }

    void Update()
    {
        if (!isDragging || !isLongPressed) return;

        Vector3 mouse = GetMouseWorldPosition();
        Vector3 raw = mouse + offsetWorld;

        float x = Mathf.Round(raw.x / gridSize) * gridSize;
        float y = Mathf.Round(raw.y / gridSize) * gridSize;
        transform.position = new Vector3(x, y, transform.position.z);
    }

    private Vector3 GetMouseWorldPosition()
    {
        if (!cam) cam = Camera.main;
        float z = cam ? Mathf.Abs(transform.position.z - cam.transform.position.z) : zDepthFallback;
        Vector3 sp = Input.mousePosition; sp.z = z;
        return cam ? cam.ScreenToWorldPoint(sp) : sp;
    }
}
