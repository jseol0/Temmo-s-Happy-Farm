using System;
using System.Runtime.InteropServices;
using UnityEngine;
using TMPro;

public class AlwaysOnTopToggle : MonoBehaviour
{
    const int HWND_TOPMOST = -1;
    const int HWND_NOTOPMOST = -2;
    const int SWP_NOSIZE = 0x0001;
    const int SWP_NOMOVE = 0x0002;
    const int SWP_SHOWWINDOW = 0x0040;

    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    private IntPtr hWnd;
    private bool isTopMost = false;

    public TextMeshProUGUI statusText;

    void Start()
    {
        hWnd = FindWindow(null, Application.productName);
        UpdateUI();
    }

    public void ToggleTopMost()
    {
        if (hWnd == IntPtr.Zero) return;

        isTopMost = !isTopMost;

        SetWindowPos(hWnd,
            isTopMost ? HWND_TOPMOST : HWND_NOTOPMOST,
            0, 0, 0, 0,
            SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);

        UpdateUI();
    }

    void UpdateUI()
    {
        if (statusText != null)
        {
            statusText.text = isTopMost ? "항상 위 상태" : "일반 창 상태";
        }
    }
}
