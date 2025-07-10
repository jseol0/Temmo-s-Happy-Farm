using UnityEngine;

public class CameraMover : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Vector3 lastMousePosition;

    void Update()
    {
        float vertical = Input.GetAxisRaw("Vertical");

        // 방향키로 위치 이동
        if (vertical != 0)
        {
            transform.position += new Vector3(0f, vertical * moveSpeed * Time.deltaTime, 0f);
        }

        // 마우스로 위치 이동
        if (Input.GetMouseButtonDown(1))
        {
            lastMousePosition = Input.mousePosition;
        }
        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            float moveY = delta.y * moveSpeed * Time.deltaTime;

            transform.position -= new Vector3(0f, moveY, 0f);

            lastMousePosition = Input.mousePosition;
        }
    }
}