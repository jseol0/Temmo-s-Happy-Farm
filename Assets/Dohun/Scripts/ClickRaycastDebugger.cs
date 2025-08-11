using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ClickRaycastDebugger : MonoBehaviour
{
    [SerializeField] private Camera targetCamera; // 지정 안하면 MainCamera 사용

    void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Input.mousePosition;

            Debug.Log("=== 클릭 레이캐스트 디버그 ===");

            // 1) UI 오브젝트 감지
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = mousePos
            };

            List<RaycastResult> uiResults = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, uiResults);

            Debug.Log($"[UI] {uiResults.Count}개 감지됨");
            foreach (var r in uiResults)
            {
                Debug.Log($" - {r.gameObject.name} (sortingOrder: {r.sortingOrder}, distance: {r.distance})");
            }

            // 2) 2D 물리 오브젝트 감지
            Vector2 worldPoint2D = targetCamera.ScreenToWorldPoint(mousePos);
            RaycastHit2D[] hits2D = Physics2D.RaycastAll(worldPoint2D, Vector2.zero);

            Debug.Log($"[Physics2D] {hits2D.Length}개 감지됨");
            foreach (var hit in hits2D)
            {
                Debug.Log($" - {hit.collider.gameObject.name}");
            }

            // 3) 3D 물리 오브젝트 감지
            Ray ray = targetCamera.ScreenPointToRay(mousePos);
            RaycastHit[] hits3D = Physics.RaycastAll(ray, Mathf.Infinity);

            Debug.Log($"[Physics3D] {hits3D.Length}개 감지됨");
            foreach (var hit in hits3D)
            {
                Debug.Log($" - {hit.collider.gameObject.name}");
            }

            Debug.Log("=== 디버그 종료 ===");
        }
    }
}
