using UnityEngine;

public class CameraMover : MonoBehaviour
{
    public float moveSpeed = 5f; // 이동 속도 (초당 유닛)

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        // 카메라 위치 이동
        if (horizontal != 0)
        {
            transform.position += new Vector3(horizontal * moveSpeed * Time.deltaTime, 0f, 0f);
        }
    }
}