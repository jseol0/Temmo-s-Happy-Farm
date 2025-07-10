#if UNITY_STANDALONE_WIN
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using TMPro;

public class WindowManager : MonoBehaviour
{
    //user32.dll �Լ� ��������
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
    const int HWND_TOPMOST = -1;
    const int HWND_NOTOPMOST = -2;
    const uint SWP_SHOWWINDOW = 0x0040;
    const int SWP_NOSIZE = 0x0001;
    const int SWP_NOMOVE = 0x0002;

    const int GWL_STYLE = -16;
    const uint WS_POPUP = 0x80000000;
    const uint WS_VISIBLE = 0x10000000;

    [Range(0.1f, 0.5f)]
    public float screenWidthRatio = 0.25f;

    private IntPtr hwnd;
    private int screenWidth;
    private int screenHeight;
    int targetWidth;

    
    private bool isTopMost = false;

    public TextMeshProUGUI statusText;

    void Start()
    {
        hwnd = FindWindow(null, Application.productName);
        if (hwnd == IntPtr.Zero) return;

        screenWidth = Display.main.systemWidth;
        screenHeight = Display.main.systemHeight;

        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        int x = screenWidth - targetWidth;
        int y = 0;

        Debug.Log($"Screen Width: {screenWidth}, Screen Height: {screenHeight}");
        Debug.Log($"Target Width: {targetWidth}, X Position: {x}, Y Position: {y}");

        // borderless
        SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);

        // â ��ġ �� ũ�� ����
        SetWindowPos(hwnd, HWND_TOP, x, y, targetWidth, screenHeight, SWP_SHOWWINDOW);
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
    }

    public void MoveWindowWithOffset(int offsetX, int offsetY) //offset 값을 받아 창 위치를 조정
    {
        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        SetWindowPos(hwnd, HWND_TOP, -offsetX, -offsetY, targetWidth, screenHeight, SWP_SHOWWINDOW);
    }

    public void ToggleTopMost()
    {
        if (hwnd == IntPtr.Zero) return;

        isTopMost = !isTopMost;

        SetWindowPos(hwnd,
            isTopMost ? (IntPtr)HWND_TOPMOST : (IntPtr)HWND_NOTOPMOST,
            0, 0, 0, 0,
            SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);

        UpdateUI();
    }

    void UpdateUI()
    {
        if (statusText != null)
        {
            statusText.text = isTopMost ? "�׻� �� ����" : "�Ϲ� â ����";
        }
    }
}
#endif
