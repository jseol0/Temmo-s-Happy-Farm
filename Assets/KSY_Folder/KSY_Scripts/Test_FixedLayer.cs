using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class Test_FixedLayer : MonoBehaviour
{
    const int HWND_TOPMOST = -1;
    const int SWP_NOSIZE = 0x0001;
    const int SWP_NOMOVE = 0x0002;
    const int SWP_SHOWWINDOW = 0x0040;

    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    void Start()
    {
        var windowName = Application.productName; // 빌드된 창 제목과 같아야 함
        IntPtr hWnd = FindWindow(null, windowName);
        SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);
    }
}
