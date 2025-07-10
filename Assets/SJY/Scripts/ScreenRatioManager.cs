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

    void Start()
    {
        hwnd = FindWindow(null, Application.productName);
        if (hwnd == IntPtr.Zero) return;

        screenWidth = Display.main.systemWidth;
        screenHeight = Display.main.systemHeight;

        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        int x = screenWidth - targetWidth;
        int y = 0;

        // borderless
        SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);

        // 창 위치 및 크기 지정
        SetWindowPos(hwnd, HWND_TOP, x, y, targetWidth, screenHeight, SWP_SHOWWINDOW);

        UpdateCanvasScaler();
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

    private void UpdateWindowRatio()
    {
        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        int x = screenWidth - targetWidth;
        int y = 0;

        SetWindowPos(hwnd, HWND_TOP, x, y, targetWidth, screenHeight, SWP_SHOWWINDOW);

        UpdateCanvasScaler();
    }

    private void UpdateCanvasScaler()
    {
        if (canvasScaler == null) return;

        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        // 기준 해상도는 고정
        canvasScaler.referenceResolution = new Vector2(1080, 1920);

        // 현재 해상도 비율 구하기
        float aspectRatio = (float)targetWidth / screenHeight;

        // 비율에 따라 match 설정
        canvasScaler.matchWidthOrHeight = aspectRatio < 0.5f ? 0f : 1f;

        // 캔버스 강제 리빌드
        Canvas.ForceUpdateCanvases();

        // 추가: RectTransform에 강제로 리빌드 트리거 (옵션)
        LayoutRebuilder.ForceRebuildLayoutImmediate(canvasScaler.GetComponent<RectTransform>());
    }
}
#endif
