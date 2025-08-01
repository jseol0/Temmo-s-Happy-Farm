using System.Collections;
using UnityEngine;

public class CameraMover : MonoBehaviour
{
    public TabEvent tabEvent;
    public ScreenRatioManager screenRatioManager;

    public float moveSpeed = 5f;
    public bool isFarmCamera = true;

    private Vector3 lastMousePosition;
    //offset값을 조정해주어야 합니다
    [SerializeField]
    private Vector3 storePostition = new Vector3(-20.34f, -9.84f, -10f);
    [SerializeField]
    private Vector3 farmPostition = new Vector3(0f, -9.84f, -10f);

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

        if (Input.GetKeyDown(KeyCode.S))
        {
            if (isFarmCamera)
            {
                transform.position = storePostition;
                isFarmCamera = false;
            }
            else
            {
                transform.position = farmPostition;
                isFarmCamera = true;
            }
        }
    }

    public void ChangeCameraPosition()
    {
        if (isFarmCamera)
        {
            transform.position = storePostition;
            tabEvent.ShowStoreTab();
            tabEvent.SetTabPosX(isFarmCamera);

            // 1프레임 뒤에 카메라 뷰 조정
            StartCoroutine(DelayedCameraUpdate(6f));

            isFarmCamera = false;
        }
        else
        {
            transform.position = farmPostition;
            tabEvent.ShowFarmTab();
            tabEvent.SetTabPosX(isFarmCamera);

            StartCoroutine(DelayedCameraUpdate(15f));

            isFarmCamera = true;
        }
    }

    private IEnumerator DelayedCameraUpdate(float newSize)
    {
        yield return null; // 1프레임 대기
        if (screenRatioManager != null)
        {
            screenRatioManager.baseOrthographicSize = newSize;
            screenRatioManager.UpdateCameraView();
        }
    }
}