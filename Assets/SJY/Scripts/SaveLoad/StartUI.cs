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
            //SaveManager.Instance.LoadData();
            SaveManager.Instance.LoadData1();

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
        //SaveManager.Instance.SaveData();
        SaveManager.Instance.SaveData1();

        selectPanel.SetActive(false);
        infoPanel.SetActive(true);
    }

    public void OnContinueButtonClick()
    {
        //SaveManager.Instance.LoadData();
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
