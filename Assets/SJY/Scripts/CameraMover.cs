using DG.Tweening;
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

    private bool isFocusing = false;
    public float followSmoothSpeed = 0.125f;

    /** 2025 08 17 추가 사항 **/
    [SerializeField] private bool lockXToZero = true;
    [SerializeField] private float minY = -50f; // 원하는 최소 Y
    [SerializeField] private float maxY = 30f;  // Y는 30까지 허용 (31 이상 불가)


    private Transform focusTarget;
    private Vector3 originalPosition;
    private float originalSize;


    void Update()
    {
        if (isFocusing) return;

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

    /** 2025 08 17 추가 사항 **/
    void LateUpdate()
    {
        if (isFocusing)
        {
            if (focusTarget != null)
            {
                Vector3 targetPos = new Vector3(focusTarget.position.x, focusTarget.position.y, transform.position.z);
                transform.position = Vector3.Lerp(transform.position, targetPos, followSmoothSpeed);
            }
            return; // 주목 중일 땐 아래 로직 실행 안 함
        }

        if (isFarmCamera)
        {
            
            float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);
            transform.position = new Vector3(0f, clampedY, transform.position.z);
        }
        else
        {
            
            transform.position = storePostition;
        }
    }

    public void ChangeCameraPosition()
    {
        //if (SaveManager.Instance.nowPlayer.UnlockedCrops[1] == true)
        if (isFocusing) return;

        //if (isFarmCamera)
        //{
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
        //}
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

    public void StartFocus(Transform target, float zoomSize)
    {
        if (isFocusing) return;

        isFocusing = true;
        focusTarget = target;

        // 연출 전 상태 저장
        originalPosition = transform.position;
        originalSize = screenRatioManager.baseOrthographicSize;

        // 줌인 애니메이션만 실행
        DOTween.To(() => screenRatioManager.baseOrthographicSize,
                   x => screenRatioManager.baseOrthographicSize = x,
                   zoomSize, 1f)
                   .OnUpdate(() => screenRatioManager.UpdateCameraView())
                   .SetEase(Ease.OutCubic);
    }

    public void EndFocus()
    {
        if (!isFocusing) return;

        focusTarget = null; // 타겟 추적 중지

        // 원래 위치와 줌으로 복귀하는 애니메이션 실행
        transform.DOMove(originalPosition, 1f).SetEase(Ease.OutCubic);
        DOTween.To(() => screenRatioManager.baseOrthographicSize,
                   x => screenRatioManager.baseOrthographicSize = x,
                   originalSize, 1f)
                   .OnUpdate(() => screenRatioManager.UpdateCameraView())
                   .SetEase(Ease.OutCubic)
                   .OnComplete(() => {
                        // 애니메이션이 완전히 끝난 후 isFocusing을 false로 변경
                        isFocusing = false;
                   });
    }
}