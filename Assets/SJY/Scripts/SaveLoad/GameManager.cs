using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public TextMeshProUGUI cropPoint;
    public TextMeshProUGUI treePoint;
    public TextMeshProUGUI gold;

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

    private void Start()
    {
        UpdateInfo();
    }

    public void UpdateInfo()
    {
        cropPoint.text = SaveManager.Instance.nowPlayer.cropPoint.ToString();
        treePoint.text = SaveManager.Instance.nowPlayer.treePoint.ToString();
        gold.text = SaveManager.Instance.nowPlayer.gold.ToString();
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
        UpdateInfo();
    }

    public void AddCropPoint(int value)
    {
        SaveManager.Instance.nowPlayer.cropPoint += value;
        UpdateInfo();
    }

    public void AddTreePoint(int value)
    {
        SaveManager.Instance.nowPlayer.cropPoint += value;
        UpdateInfo();
    }
}
