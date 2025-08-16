using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerInfo playerInfoUI;

    public bool isCropMode = false;
    public CropData CurrentCropData { get; private set; }
    private Camera mainCamera;

    public void SetCropMode(CropData data)
    {
        if (data == null)
        {
            Debug.LogWarning("작물 선택 모드 진입시 작물종류 설정 문제");
        }
        isCropMode = true;
        CurrentCropData = data;
    }

    public void EndCropMode()
    {
        CurrentCropData = null;
        isCropMode = false;
        // 크롭모드 종료 트리거 
        EventManager.Trigger(new EndCropModeEvent());
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (isCropMode)
            {
                Vector2 mousePos = Input.mousePosition;
                Vector2 mousePosWorld = mainCamera.ScreenToWorldPoint(mousePos);
                var hits = Physics2D.OverlapCircleAll(mousePosWorld, 0.05f);
                foreach (var hit in hits)
                {
                    if (hit.gameObject.TryGetComponent<FarmController>(out var farm))
                    {

                        farm.SetNextCrop(GameManager.Instance.CurrentCropData.type);
                        GameManager.Instance.EndCropMode();
                    }
                }
            }
            else
                BuildManager.Instance.Build();
        }

        if (Input.GetKeyDown(KeyCode.Mouse1) && isCropMode)
        {
            if (isCropMode)
                EndCropMode();
        }
    }

    public void Save()
    {
        SaveManager.Instance.SaveData1();
    }

    public void Exit()
    {
        Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    public void AddGold(int value)
    {
        SaveManager.Instance.nowPlayer.gold += value;
        playerInfoUI.UpdateInfo();
    }

    public void AddCropPoint(int value)
    {
        SaveManager.Instance.nowPlayer.cropPoint += value;
        playerInfoUI.UpdateInfo();
    }

    public void AddTreePoint(int value)
    {
        SaveManager.Instance.nowPlayer.treePoint += value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendGold(int value)
    {
        if (SaveManager.Instance.nowPlayer.gold - value < 0)
            return;
        SaveManager.Instance.nowPlayer.gold -= value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendCropPoint(int value)
    {
        if (SaveManager.Instance.nowPlayer.cropPoint - value < 0)
            return;
        SaveManager.Instance.nowPlayer.cropPoint -= value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendTreePoint(int value)
    {
        if (SaveManager.Instance.nowPlayer.treePoint - value < 0)
            return;
        SaveManager.Instance.nowPlayer.treePoint -= value;
        playerInfoUI.UpdateInfo();
    }
}
