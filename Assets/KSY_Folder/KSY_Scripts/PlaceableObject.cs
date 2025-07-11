using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private float zDepth = 5f;

    void OnMouseDown()
    {
        if (Input.GetMouseButton(1)) // 우클릭이면 삭제
        {
            Destroy(gameObject);
            return;
        }

        // 좌클릭 → 드래그 시작
        if (Input.GetMouseButton(0))
        {
            isDragging = true;
            offset = transform.position - GetMouseWorldPosition();
        }
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            Vector3 pos = GetMouseWorldPosition() + offset;

            // 격자 스냅 적용
            float gridSize = 1f;
            float x = Mathf.Round(pos.x / gridSize) * gridSize;
            float y = Mathf.Round(pos.y / gridSize) * gridSize;

            transform.position = new Vector3(x, y, transform.position.z);
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 screenPos = Input.mousePosition;
        screenPos.z = zDepth;
        return Camera.main.ScreenToWorldPoint(screenPos);
    }
}
