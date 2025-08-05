#if UNITY_STANDALONE_WIN
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class ScreenRatioManager : MonoBehaviour
{
    //user32.dll 함수 가져오기
    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    static extern uint GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    static extern uint SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
        int X, int Y, int cx, int cy, uint uFlags);

    static readonly IntPtr HWND_TOP = IntPtr.Zero;
    const uint SWP_SHOWWINDOW = 0x0040;

    const int GWL_STYLE = -16;
    const uint WS_POPUP = 0x80000000;
    const uint WS_VISIBLE = 0x10000000;

    [Range(0.1f, 0.5f)]
    public float screenWidthRatio = 0.25f;

    private IntPtr hwnd;
    private int screenWidth;
    private int screenHeight;
    private int targetWidth;

    //캔버스 사이즈 조절
    public CanvasScaler canvasScaler;

    //씬 구성요소 사이즈 조절
    public Camera mainCamera;
    public float baseOrthographicSize = 15f;
    public bool isCameraViewChanged = false;

    void Start()
    {
#if UNITY_EDITOR
        Debug.Log("Editor 모드 - 창 크기 조정 생략, 카메라뷰는 테스트 가능");
        screenWidth = Screen.width;
        screenHeight = Screen.height;
        targetWidth = screenWidth;

        UpdateCameraView();
#else
    hwnd = FindWindow(null, Application.productName);
        if (hwnd == IntPtr.Zero) return;

        screenWidth = Display.main.systemWidth;
        screenHeight = Display.main.systemHeight;

        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        
        //int x = screenWidth - targetWidth;
        //int y = 0;

        // borderless
        SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);

        // 창 위치 및 크기 지정
        UpdateWindowRatio();
#endif
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (screenWidthRatio < 0.35f)
            {
                screenWidthRatio += 0.10f;

                UpdateWindowRatio();
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (screenWidthRatio > 0.15f)
            {
                screenWidthRatio -= 0.10f;

                UpdateWindowRatio();
            }
        }
    }

    public void UpdateWindowRatio()
    {
        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        int x = screenWidth - targetWidth;
        int y = 0;

        SetWindowPos(hwnd, HWND_TOP, x, y, targetWidth, screenHeight, SWP_SHOWWINDOW);

        UpdateCanvasScaler();
        UpdateCameraView();
    }

    private void UpdateCanvasScaler()
    {
        if (canvasScaler == null) return;

        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        canvasScaler.referenceResolution = new Vector2(1080, 1920);

        float aspectRatio = (float)targetWidth / screenHeight;

        canvasScaler.matchWidthOrHeight = aspectRatio < 0.5f ? 0f : 1f;

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(canvasScaler.GetComponent<RectTransform>());
    }

    //씬 구성요소 사이즈 조절을 카메라의 orthographicSize로 조절했습니다
    public void UpdateCameraView()
    {
        if (mainCamera == null) return;

        //float currentAspect = (float)targetWidth / screenHeight;
        float currentAspect = Mathf.Max(0.01f, (float)targetWidth / screenHeight);
        float baseAspect = 1080f / 1920f;

        // 가로가 줄어들수록 카메라 확대해서 더 많이 보이게
        float sizeFactor = baseAspect / currentAspect;
        float newSize = baseOrthographicSize * sizeFactor;

        mainCamera.orthographicSize = newSize;
    }
}
#endif
