using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private float zDepth = 5f; 

    void OnMouseDown()
    {
        isDragging = true;

        Vector3 mouseWorldPos = GetMouseWorldPosition();
        offset = transform.position - mouseWorldPos;
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            Vector3 mousePos = GetMouseWorldPosition();
            Vector3 targetPos = mousePos + offset;

           
            float gridSize = 1f;
            float x = Mathf.Round(targetPos.x / gridSize) * gridSize;
            float y = Mathf.Round(targetPos.y / gridSize) * gridSize;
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
