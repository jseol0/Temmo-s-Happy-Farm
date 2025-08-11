using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerInfo playerInfoUI;

    public bool isCropMode = false;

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
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && isCropMode)
        {
            BuildManager.Instance.Build();
        }

        if (Input.GetKeyDown(KeyCode.Mouse1) && isCropMode)
        {
            if (isCropMode)
                isCropMode = false;
            Debug.Log(isCropMode);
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
        SaveManager.Instance.nowPlayer.cropPoint += value;
        playerInfoUI.UpdateInfo();
    }
}
