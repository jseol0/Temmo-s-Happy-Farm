#if UNITY_STANDALONE_WIN
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.XR;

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
    public float screenHeightRatio = 0.25f;

    private IntPtr hwnd;
    private int screenWidth;
    private int screenHeight;
    int targetHeight;

    void Start()
    {
        hwnd = FindWindow(null, Application.productName);
        if (hwnd == IntPtr.Zero) return;

        screenWidth = Display.main.systemWidth;
        screenHeight = Display.main.systemHeight;

        targetHeight = Mathf.RoundToInt(screenHeight * screenHeightRatio);
        int x = 0;
        int y = screenHeight - targetHeight;

        // borderless 스타일 적용
        SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);

        // 창 위치 및 크기 지정
        SetWindowPos(hwnd, HWND_TOP, x, y, screenWidth, targetHeight, SWP_SHOWWINDOW);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (screenHeightRatio <= 0.75f)
            {
                screenHeightRatio += 0.25f;

                UpdateWindowRatio();
            }
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (screenHeightRatio >= 0.5f)
            {
                screenHeightRatio -= 0.25f;

                UpdateWindowRatio();
            }
        }
    }

    private void UpdateWindowRatio()
    {
        targetHeight = Mathf.RoundToInt(screenHeight * screenHeightRatio);
        int x = 0;
        int y = screenHeight - targetHeight;

        SetWindowPos(hwnd, HWND_TOP, x, y, screenWidth, targetHeight, SWP_SHOWWINDOW);
    }
}
#endif
