using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraMover : MonoBehaviour
{
    public TabEvent tabEvent;
    public WindowManager windowManager;

    public float moveSpeed = 5f;
    public bool isFarmCamera = true;

    private Vector3 lastMousePosition;
    //offset값을 조정해주어야 합니다
    [SerializeField]
    private Vector3 storePostition = new Vector3(-20.34f, -14.84f, -10f);
    [SerializeField]
    private Vector3 farmPostition = new Vector3(0f, -9.84f, -10f);

    public bool isFocusing = false;
    public float followSmoothSpeed = 0.125f;

    private Camera cam;
    public Tilemap mapBoundaryTilemap;
    private float worldMinX, worldMaxX, worldMinY, worldMaxY; // 타일맵 경계값

    /** 2025 08 17 추가 사항 **/
    //[SerializeField] private bool lockXToZero = true;
    [SerializeField] private float minY = -50f; // 원하는 최소 Y
    [SerializeField] private float maxY = 30f;  // Y는 30까지 허용 (31 이상 불가)

    [Header("입력 방지 UI")]
    public GameObject inputBlockerPanel;

    void Awake()
    {
        cam = GetComponent<Camera>();

        if (mapBoundaryTilemap != null)
        {
            worldMinX = mapBoundaryTilemap.localBounds.min.x;
            worldMaxX = mapBoundaryTilemap.localBounds.max.x;
            worldMinY = mapBoundaryTilemap.localBounds.min.y;
            worldMaxY = mapBoundaryTilemap.localBounds.max.y;

            Debug.Log($"[카메라 경계 자동 계산 완료] X({worldMinX} ~ {worldMaxX}), Y({worldMinY} ~ {worldMaxY})");
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsUIInputActive)
        {
            Debug.Log("카메라 이동이 UI 입력 때문에 막혔습니다!");
            return;
        }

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
        if (isFocusing) return;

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
        if (windowManager != null)
        {
            windowManager.baseOrthographicSize = newSize;
            windowManager.UpdateCameraView();
        }
    }

    public void FocusOnTarget(Transform focusTarget, float duration, float zoomSize)
    {
        if (isFocusing) return;
        StartCoroutine(FocusRoutine(focusTarget, duration, zoomSize));
    }

    private IEnumerator FocusRoutine(Transform focusTarget, float duration, float zoomSize)
    {
        isFocusing = true;
        if (inputBlockerPanel != null) inputBlockerPanel.SetActive(true);

        // 연출 전 원래 상태를 기억
        Vector3 originalPosition = transform.position;
        float originalSize = windowManager.baseOrthographicSize;

        // DOTween을 사용하여 1초 동안 부드럽게 줌인
        DOTween.To(() => windowManager.baseOrthographicSize,
         x => windowManager.baseOrthographicSize = x,
         zoomSize, 1f)
         .OnUpdate(() => windowManager.UpdateCameraView())
         .SetEase(Ease.OutCubic);

        // 연출이 진행되는 전체 시간(duration)을 기록할 타이머
        float timer = 0f;

        // 지정된 시간(duration) 동안 매 프레임 타겟을 따라감
        while (timer < duration)
        {
            if (focusTarget != null)
            {
                Vector3 targetPos = new Vector3(focusTarget.position.x, focusTarget.position.y, transform.position.z);
                transform.position = Vector3.Lerp(transform.position, targetPos, followSmoothSpeed);
            }
            timer += Time.deltaTime;

            yield return null; // 다음 프레임까지 대기
        }

        // 다시 1초 동안 원래 줌으로 복귀
        transform.DOMove(originalPosition, 1f).SetEase(Ease.OutCubic);
        DOTween.To(() => windowManager.baseOrthographicSize,
                 x => windowManager.baseOrthographicSize = x,
                 originalSize, 1f)
                 .OnUpdate(() => windowManager.UpdateCameraView())
                 .SetEase(Ease.OutCubic);

        // 줌아웃 애니메이션이 끝날 때까지 1초 대기
        yield return new WaitForSeconds(1f);

        if (inputBlockerPanel != null) inputBlockerPanel.SetActive(false);
        isFocusing = false;
    }

    // UpgradePanel용: UpgradePanel이 닫힐 때까지 지속적으로 줌 유지
    public void FocusOnTargetUntilRelease(Transform focusTarget, float zoomSize)
    {
        if (isFocusing) return;
        StartCoroutine(FocusUntilReleaseRoutine(focusTarget, zoomSize));
    }

    private IEnumerator FocusUntilReleaseRoutine(Transform focusTarget, float zoomSize)
    {
        isFocusing = true;
        Vector3 originalPosition = transform.position;
        float originalSize = windowManager.baseOrthographicSize;

        DOTween.To(() => windowManager.baseOrthographicSize,
            x => windowManager.baseOrthographicSize = x,
            zoomSize, 1f)
            .OnUpdate(() => windowManager.UpdateCameraView())
            .SetEase(Ease.OutCubic);

        while (isFocusing && focusTarget != null)
        {
            Vector3 targetPos = new Vector3(focusTarget.position.x, focusTarget.position.y, transform.position.z);

            if (mapBoundaryTilemap != null)
            {
                float camHalfHeight = cam.orthographicSize;
                float camHalfWidth = camHalfHeight * cam.aspect;

                if ((worldMaxX - worldMinX) < (camHalfWidth * 2)) { targetPos.x = (worldMaxX + worldMinX) / 2; }
                else { targetPos.x = Mathf.Clamp(targetPos.x, worldMinX + camHalfWidth, worldMaxX - camHalfWidth); }

                if ((worldMaxY - worldMinY) < (camHalfHeight * 2)) { targetPos.y = (worldMaxY + worldMinY) / 2; }
                else { targetPos.y = Mathf.Clamp(targetPos.y, worldMinY + camHalfHeight, worldMaxY - camHalfHeight); }
            }

            transform.position = Vector3.Lerp(transform.position, targetPos, followSmoothSpeed);
            yield return null;
        }

        transform.DOMove(originalPosition, 1f).SetEase(Ease.OutCubic);
        DOTween.To(() => windowManager.baseOrthographicSize,
            x => windowManager.baseOrthographicSize = x,
            originalSize, 1f)
            .OnUpdate(() => windowManager.UpdateCameraView())
            .SetEase(Ease.OutCubic);
    }

}