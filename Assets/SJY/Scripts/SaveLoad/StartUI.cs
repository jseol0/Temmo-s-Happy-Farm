using System;
using System.IO;
using TMPro;
using UnityEngine;

public class StartUI : MonoBehaviour
{
    public GameObject infoPanel;
    public GameObject selectPanel;

    public GameObject startButton;

    private string filePath => SaveManager.Instance.path + "0";

    void Start()
    {
        UpdateUI();
        SaveManager.Instance.DataClear();
    }

    void UpdateUI()
    {
        if (File.Exists(filePath))
        {
            SaveManager.Instance.LoadData1();

            selectPanel.SetActive(false);

            startButton.SetActive(false);
        }
        else
        {
            selectPanel.SetActive(true);

            startButton.SetActive(true);
        }
        GameManager.Instance.playerInfoUI.UpdateInfo();
    }

    public void OnStartButtonClick()
    {
        SaveManager.Instance.nowPlayer.startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        SaveManager.Instance.SaveData1();
        SaveManager.Instance.LoadData1();

        selectPanel.SetActive(false);
        infoPanel.SetActive(true);
    }

    public void OnContinueButtonClick()
    {
        SaveManager.Instance.LoadData1();

        selectPanel.SetActive(false);
        infoPanel.SetActive(true);
    }

    public void OnResetButtonClick()
    {
        SaveManager.Instance.DeleteSave();
        UpdateUI();
    }
}
