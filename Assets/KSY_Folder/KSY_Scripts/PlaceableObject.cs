using System.Runtime.Serialization;
using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;

    void OnMouseDown()
    {
        if (ObjectManager.Instance.deleteMode)
        {
            Destroy(gameObject);
            return;
        }

        isDragging = true;
        offset = transform.position - GetMouseWorldPosition();
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            transform.position = GetMouseWorldPosition() + offset;
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 5f; // 카메라에서 얼마나 떨어질지
        return Camera.main.ScreenToWorldPoint(mousePos);
    }
}
