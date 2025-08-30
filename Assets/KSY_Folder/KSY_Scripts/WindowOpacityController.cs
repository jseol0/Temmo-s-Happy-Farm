// WindowOpacityController.cs
// 에디터: 화면 오버레이로 투명도 시뮬레이션
// 윈도우 빌드: 실제 레이어드 윈도우 투명도 적용

using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.UI;
using UnityEngine.EventSystems;
#endif

public class WindowOpacityController : MonoBehaviour
{
    [Range(0f, 1f)] public float safeMinAlpha = 0.25f;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    // Win32
    const int GWL_EXSTYLE = -20;
    const int WS_EX_LAYERED = 0x00080000;
    const int WS_EX_TRANSPARENT = 0x00000020;
    const uint LWA_ALPHA = 0x2;
    const int SW_RESTORE = 9;

    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
    const uint SWP_NOSIZE = 0x0001;
    const uint SWP_NOMOVE = 0x0002;
    const uint SWP_NOACTIVATE = 0x0010;
    const uint SWP_SHOWWINDOW = 0x0040;

    [DllImport("user32.dll", EntryPoint="GetWindowLongA")]  static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint="SetWindowLongA")]  static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);
    [DllImport("user32.dll", EntryPoint="GetWindowLongPtrA")] static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll", EntryPoint="SetWindowLongPtrA")] static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
    [DllImport("user32.dll", SetLastError=true)] static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);
    [DllImport("user32.dll", SetLastError=true)] static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
        => (IntPtr.Size == 8) ? GetWindowLongPtr64(hWnd, nIndex) : (IntPtr)GetWindowLong32(hWnd, nIndex);

    static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
        => (IntPtr.Size == 8) ? SetWindowLongPtr64(hWnd, nIndex, dwNewLong)
                              : (IntPtr)SetWindowLong32(hWnd, nIndex, dwNewLong.ToInt32());

    IntPtr _hwnd = IntPtr.Zero;
    float _currentAlpha = 1f;
    bool _clickThrough = false;
    bool _topMost = false;

    void Awake() { DontDestroyOnLoad(gameObject); }

    IEnumerator Start()
    {
        yield return null;
        for (int i = 0; i < 60; i++)
        {
            _hwnd = Process.GetCurrentProcess().MainWindowHandle;
            if (_hwnd != IntPtr.Zero) break;
            yield return null;
        }
        if (_hwnd != IntPtr.Zero)
        {
            ApplyAlphaInternal(1f, true);
            SetClickThrough(false);
            Application.runInBackground = false;
        }
    }

    public void SetOpacity(float a)
    {
        if (_hwnd == IntPtr.Zero) return;
        a = Mathf.Clamp01(a);
        if (a < 0.999f && a < safeMinAlpha) a = safeMinAlpha;
        ApplyAlphaInternal(a, false);
    }

    public void SetClickThrough(bool enable)
    {
        if (_hwnd == IntPtr.Zero) return;
        long style = GetWindowLongPtr(_hwnd, GWL_EXSTYLE).ToInt64();
        style = enable ? (style | WS_EX_TRANSPARENT) : (style & ~WS_EX_TRANSPARENT);
        SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)style);
        _clickThrough = enable;
    }

    public void SetAlwaysOnTop(bool enable)
    {
        if (_hwnd == IntPtr.Zero) return;
        SetWindowPos(_hwnd, enable ? HWND_TOPMOST : HWND_NOTOPMOST, 0, 0, 0, 0,
            SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
        _topMost = enable;
    }

    void ApplyAlphaInternal(float a, bool force)
    {
        if (_hwnd == IntPtr.Zero) return;
        if (!force && Mathf.Approximately(_currentAlpha, a)) return;

        bool needLayered = a < 0.999f;
        long style = GetWindowLongPtr(_hwnd, GWL_EXSTYLE).ToInt64();

        if (needLayered)
        {
            style |= WS_EX_LAYERED;
            SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)style);
            byte alpha = (byte)Mathf.RoundToInt(a * 255f);
            SetLayeredWindowAttributes(_hwnd, 0, alpha, LWA_ALPHA);
            Application.runInBackground = true;
        }
        else
        {
            style &= ~WS_EX_LAYERED;
            style &= ~WS_EX_TRANSPARENT;
            SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)style);
            SetLayeredWindowAttributes(_hwnd, 0, 255, LWA_ALPHA);
            _clickThrough = false;
            Application.runInBackground = false;
        }
        _currentAlpha = a;
    }

    public void HardRecover()
    {
        if (_hwnd == IntPtr.Zero) return;
        long ex = GetWindowLongPtr(_hwnd, GWL_EXSTYLE).ToInt64();
        ex &= ~(WS_EX_LAYERED | WS_EX_TRANSPARENT);
        SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)ex);
        SetLayeredWindowAttributes(_hwnd, 0, 255, LWA_ALPHA);
        _currentAlpha = 1f;
        _clickThrough = false;
        ShowWindow(_hwnd, SW_RESTORE);
        SetForegroundWindow(_hwnd);
        Application.runInBackground = true;
        Time.timeScale = 1f;
    }

    void OnDestroy() { RestoreStyles(); }
    void OnApplicationQuit() { RestoreStyles(); }

    void RestoreStyles()
    {
        if (_hwnd == IntPtr.Zero) return;
        long ex = GetWindowLongPtr(_hwnd, GWL_EXSTYLE).ToInt64();
        ex &= ~(WS_EX_LAYERED | WS_EX_TRANSPARENT);
        SetWindowLongPtr(_hwnd, GWL_EXSTYLE, (IntPtr)ex);
        SetAlwaysOnTop(false);
        Application.runInBackground = false;
    }

#else
    // Editor/Other: Game 뷰 오버레이로 시뮬레이션
    const int OverlaySort = 32767;

    Canvas _overlayCanvas;
    Image _overlayImage;
    bool _clickThroughSim = false;
    bool _eventSystemWasEnabled = true;
    float _currentAlpha = 1f;

    void Awake() { DontDestroyOnLoad(gameObject); }

    public void SetOpacity(float a)
    {
        a = Mathf.Clamp01(a);
        if (a < 0.999f && a < safeMinAlpha) a = safeMinAlpha;
        EnsureOverlay();
        float overlayAlpha = 1f - a;
        _overlayImage.color = new Color(0f, 0f, 0f, overlayAlpha);
        _currentAlpha = a;
    }

    public void SetClickThrough(bool enable)
    {
        _clickThroughSim = enable;
        var es = EventSystem.current;
        if (es)
        {
            if (enable)
            {
                _eventSystemWasEnabled = es.enabled;
                es.enabled = false;
            }
            else
            {
                es.enabled = _eventSystemWasEnabled;
            }
        }
    }

    public void SetAlwaysOnTop(bool enable)
    {
        // 에디터에선 의미 없음
    }

    public void HardRecover()
    {
        RemoveOverlay();
        var es = EventSystem.current;
        if (es) es.enabled = true;
        _clickThroughSim = false;
        _currentAlpha = 1f;
        Time.timeScale = 1f;
    }

    void EnsureOverlay()
    {
        if (_overlayCanvas) return;

        var root = new GameObject("EditorOpacityOverlay");
        _overlayCanvas = root.AddComponent<Canvas>();
        _overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _overlayCanvas.sortingOrder = OverlaySort;

        root.AddComponent<CanvasScaler>();
        root.AddComponent<GraphicRaycaster>();

        var imgGo = new GameObject("Dim");
        imgGo.transform.SetParent(root.transform, false);
        _overlayImage = imgGo.AddComponent<Image>();
        _overlayImage.raycastTarget = false;

        var rt = _overlayImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        DontDestroyOnLoad(root);
    }

    void RemoveOverlay()
    {
        if (_overlayCanvas)
        {
            Destroy(_overlayCanvas.gameObject);
            _overlayCanvas = null;
            _overlayImage = null;
        }
    }
#endif
}
