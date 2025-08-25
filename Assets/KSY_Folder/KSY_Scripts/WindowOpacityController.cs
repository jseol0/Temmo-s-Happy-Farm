// WindowOpacityController.cs
#if UNITY_STANDALONE_WIN
using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

public class WindowOpacityController : MonoBehaviour
{
    const int GWL_EXSTYLE = -20;
    const int WS_EX_LAYERED = 0x00080000;
    const int WS_EX_TRANSPARENT = 0x00000020;
    const uint LWA_ALPHA = 0x2;

    [DllImport("user32.dll", EntryPoint = "GetWindowLongA")] static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongA")] static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrA")] static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrA")] static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
    [DllImport("user32.dll", SetLastError = true)] static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

    static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
        => (IntPtr.Size == 8) ? GetWindowLongPtr64(hWnd, nIndex) : (IntPtr)GetWindowLong32(hWnd, nIndex);

    static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
        => (IntPtr.Size == 8) ? SetWindowLongPtr64(hWnd, nIndex, dwNewLong) : (IntPtr)SetWindowLong32(hWnd, nIndex, dwNewLong.ToInt32());

    IntPtr _hwnd = IntPtr.Zero;
    bool _clickThrough = false;
    float _currentAlpha = 1f;
    public bool useSafeMinAlpha = true;
    public float safeMinAlpha = 0.25f;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    IEnumerator Start()
    {
        yield return null;
        for (int i = 0; i < 60; i++)
        {
            _hwnd = Process.GetCurrentProcess().MainWindowHandle;
            if (_hwnd != IntPtr.Zero) break;
            yield return null;
        }
        if (_hwnd == IntPtr.Zero) yield break;
        ApplyAlphaInternal(1f, force: true);
    }

    public void SetOpacity(float a)
    {
        if (useSafeMinAlpha) a = Mathf.Max(a, safeMinAlpha);
        a = Mathf.Clamp01(a);
        ApplyAlphaInternal(a, force: false);
    }

    public void SetClickThrough(bool enable)
    {
        if (_hwnd == IntPtr.Zero) return;
        var style = GetWindowLongPtr(_hwnd, GWL_EXSTYLE).ToInt64();
        if (enable) style |= WS_EX_TRANSPARENT;
        else style &= ~WS_EX_TRANSPARENT;
        SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)style);
        _clickThrough = enable;
    }

    void ApplyAlphaInternal(float a, bool force)
    {
        if (_hwnd == IntPtr.Zero) return;
        if (!force && Mathf.Approximately(_currentAlpha, a)) return;

        bool needLayered = a < 0.999f;
        var style = GetWindowLongPtr(_hwnd, GWL_EXSTYLE).ToInt64();

        if (needLayered) style |= WS_EX_LAYERED;
        else
        {
            style &= ~WS_EX_LAYERED;
            _clickThrough = false;
        }

        SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)style);

        if (needLayered)
        {
            byte alpha = (byte)Mathf.RoundToInt(a * 255f);
            SetLayeredWindowAttributes(_hwnd, 0, alpha, LWA_ALPHA);
        }

        if (!needLayered) SetClickThrough(false);
        _currentAlpha = a;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) SetClickThrough(!_clickThrough);
        if (Input.GetKeyDown(KeyCode.F2)) SetOpacity(0.6f);
        if (Input.GetKeyDown(KeyCode.F3)) { SetOpacity(1f); SetClickThrough(false); }
    }
}
#endif
