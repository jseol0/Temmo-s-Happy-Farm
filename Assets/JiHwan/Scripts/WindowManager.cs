#if UNITY_STANDALONE_WIN
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WindowManager : MonoBehaviour
{
    #region DllImports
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
    #endregion

    #region Constants
    static readonly IntPtr HWND_TOP = IntPtr.Zero;
    const int HWND_TOPMOST = -1;
    const int HWND_NOTOPMOST = -2;
    const uint SWP_SHOWWINDOW = 0x0040;
    const int SWP_NOSIZE = 0x0001;
    const int SWP_NOMOVE = 0x0002;

    const int GWL_STYLE = -16;
    const uint WS_POPUP = 0x80000000;
    const uint WS_VISIBLE = 0x10000000;
    private const int MinOffset = 0;
    private const int MaxOffset = 50;
    #endregion

    private IntPtr hwnd; // 현재 창의 핸들
    private int screenWidth;
    private int screenHeight;
    int targetWidth;

    public CanvasScaler canvasScaler;
    public RectTransform playerInfo;

    private bool isTopMost = false; // 상단 고정 여부

    [Header("씬 구성요소 사이즈 조절")]
    public Camera mainCamera;
    public float baseOrthographicSize = 15f;
    public bool isCameraViewChanged = false;

    [Header("화면 너비 비율")]
    [Range(0.1f, 0.5f)]
    public float screenWidthRatio = 0.25f;

    [Header("offset 입력 필드")]
    public TMP_InputField XoffsetInput;
    public TMP_InputField YoffsetInput;

    #region Event Handlers

    public void OnOffsetInputChanged()
    {
        int x = 0, y = 0;
        int.TryParse(XoffsetInput.text, out x);
        int.TryParse(YoffsetInput.text, out y);


        MoveWindowWithOffset(x, y);
        playerInfo.anchoredPosition = new Vector2(playerInfo.anchoredPosition.x, -y * 1.75f);
        //Vector2 screenPos = new Vector2(0, Screen.height - y);

        ////스크린 좌표 -> UI 좌표 변환
        //RectTransformUtility.ScreenPointToLocalPointInRectangle(
        //    playerInfo.parent as RectTransform,
        //    screenPos,
        //    null,
        //    out Vector2 localPos
        //);

        //playerInfo.anchoredPosition = new Vector2(playerInfo.anchoredPosition.x, localPos.y);
    }

    #endregion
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

        ToggleTopMost();
#endif
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsUIInputActive)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (screenWidthRatio < 0.35f)
            {
                screenWidthRatio += 0.10f;

                UpdateWindowRatio();
                OnOffsetInputChanged();
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (screenWidthRatio > 0.15f)
            {
                screenWidthRatio -= 0.10f;

                UpdateWindowRatio();
                OnOffsetInputChanged();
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
        UpdateCameraView();
    }

    private void UpdateCanvasScaler()
    {
        if (canvasScaler == null) return;

        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        // ���� �ػ󵵴� ����
        canvasScaler.referenceResolution = new Vector2(1080, 1920);

        // ���� �ػ� ���� ���ϱ�
        float aspectRatio = (float)targetWidth / screenHeight;

        // ������ ���� match ����
        canvasScaler.matchWidthOrHeight = aspectRatio < 0.5f ? 0f : 1f;

        // ĵ���� ���� ������
        Canvas.ForceUpdateCanvases();

        // �߰�: RectTransform�� ������ ������ Ʈ���� (�ɼ�)
        LayoutRebuilder.ForceRebuildLayoutImmediate(canvasScaler.GetComponent<RectTransform>());
    }

    public void UpdateCameraView()
    {
        if (mainCamera == null) return;

        float currentAspect = Mathf.Max(0.01f, (float)targetWidth / screenHeight);
        float baseAspect = 1080f / 1920f;

        // 가로가 줄어들수록 카메라 확대해서 더 많이 보이게
        float sizeFactor = baseAspect / currentAspect;
        float newSize = baseOrthographicSize * sizeFactor;

        mainCamera.orthographicSize = newSize;
    }

    public void ClampXOffset()
    {
        int x;
        if (int.TryParse(XoffsetInput.text, out x))
        {
            x = Mathf.Clamp(x, MinOffset, MaxOffset);
            // 2의 배수로 보정
            x = Mathf.RoundToInt(x / 2.0f) * 2;
            XoffsetInput.text = x.ToString();
        }
    }

    public void ClampYOffset()
    {
        int y;
        if (int.TryParse(YoffsetInput.text, out y))
        {
            y = Mathf.Clamp(y, MinOffset, MaxOffset);
            // 2의 배수로 보정
            y = Mathf.RoundToInt(y / 2.0f) * 2;
            YoffsetInput.text = y.ToString();
        }
    }
    //offset 값 증감 버튼에 넣을 함수 (값 변경 후 자동으로 이벤트 호출됨)
    public void IncreaseXOffset()
    {
        int x = 0;
        int.TryParse(XoffsetInput.text, out x);
        x = Mathf.Clamp(x + 2, MinOffset, MaxOffset);
        XoffsetInput.text = x.ToString();
    }
    public void DecreaseXOffset()
    {
        int x = 0;
        int.TryParse(XoffsetInput.text, out x);
        x = Mathf.Clamp(x - 2, MinOffset, MaxOffset);
        XoffsetInput.text = x.ToString();
    }
    public void IncreaseYOffset()
    {
        int y = 0;
        int.TryParse(YoffsetInput.text, out y);
        y = Mathf.Clamp(y + 2, MinOffset, MaxOffset);
        YoffsetInput.text = y.ToString();
    }
    public void DecreaseYOffset()
    {
        int y = 0;
        int.TryParse(YoffsetInput.text, out y);
        y = Mathf.Clamp(y - 2, MinOffset, MaxOffset);
        YoffsetInput.text = y.ToString();
    }
    public void MoveWindowWithOffset(int offsetX, int offsetY) //offset 값을 받아 창 위치를 조정
    {

        targetWidth = Mathf.RoundToInt(screenWidth * screenWidthRatio);
        int x = screenWidth - targetWidth;
        int y = 0;

        bool test = false;
        test = SetWindowPos(hwnd, HWND_TOP, x - offsetX, y - offsetY, targetWidth, screenHeight, SWP_SHOWWINDOW);
    }

    public void ToggleTopMost()
    {
        if (hwnd == IntPtr.Zero) return;

        isTopMost = !isTopMost;

        SetWindowPos(hwnd,
            isTopMost ? (IntPtr)HWND_TOPMOST : (IntPtr)HWND_NOTOPMOST,
            0, 0, 0, 0,
            SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);

    }

}
#endif
