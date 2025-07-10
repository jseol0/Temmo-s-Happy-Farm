using UnityEngine;
using System.Runtime.InteropServices;

public class BorderlessWindowManager : MonoBehaviour
{
#if UNITY_STANDALONE_WIN
    [DllImport("user32.dll")]
    static extern int SetWindowLong(System.IntPtr hWnd, int nIndex, uint dwNewLong);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(System.IntPtr hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    static extern System.IntPtr GetActiveWindow();

    const int GWL_STYLE = -16;
    const uint WS_POPUP = 0x80000000;
    const uint SWP_SHOWWINDOW = 0x0040;

    private static System.IntPtr windowHandle;

    void Start() // 윈도우 창 설정
    {
        windowHandle = GetActiveWindow();

        // Borderless 설정
        SetWindowLong(windowHandle, GWL_STYLE, WS_POPUP);

        // 처음 창 위치 설정 (예: 100, 100)
        MoveWindowWithOffset(1920-1080/2, 0);
    }

    public void MoveWindowWithOffset(int offsetX, int offsetY) //offset 값을 받아 창 위치를 조정
    {
        SetWindowPos(windowHandle, 0, -offsetX, -offsetY, 1080/2, 1920/2, SWP_SHOWWINDOW);
    }
#endif
}
