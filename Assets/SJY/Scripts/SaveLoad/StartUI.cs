using System;
using System.IO;
using TMPro;
using UnityEngine;

public class StartUI : MonoBehaviour
{
    public GameObject infoPanel;
    public GameObject selectPanel;

    public GameObject startButton;
    public GameObject continueButton;
    public GameObject resetButton;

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
            SaveManager.Instance.LoadData();

            startButton.SetActive(false);
            continueButton.SetActive(true);
            resetButton.SetActive(true);
        }
        else
        {
            startButton.SetActive(true);
            continueButton.SetActive(false);
            resetButton.SetActive(false);
        }
    }

    public void OnStartButtonClick()
    {
        SaveManager.Instance.nowPlayer.startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Debug.Log(SaveManager.Instance.nowPlayer.startTime);
        SaveManager.Instance.SaveData();

        selectPanel.SetActive(false);
        infoPanel.SetActive(true);
    }

    public void OnContinueButtonClick()
    {
        SaveManager.Instance.LoadData();

        Debug.Log(SaveManager.Instance.nowPlayer.startTime);

        selectPanel.SetActive(false);
        infoPanel.SetActive(true);
    }

    public void OnResetButtonClick()
    {
        SaveManager.Instance.DeleteSave();
        UpdateUI();
    }
}
