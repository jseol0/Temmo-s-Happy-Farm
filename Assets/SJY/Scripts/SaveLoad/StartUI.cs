using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using System.Diagnostics;

public class StartUI : MonoBehaviour
{
    public GameObject infoPanel;
    public GameObject selectPanel;
    //DaeHyun Edit
    public GameObject MorningPanel;
    public GameObject AfternoonPanel;
    public GameObject EveningPanel;
    public GameObject NightPanel;
    //DaeHyun Edit

    public GameObject startButton;

    private string filePath => SaveManager.Instance.path + "0";

    void Start()
    {
        UpdateUI();
        SetTimePanel();
    }

    private void SetTimePanel()
    {
        DateTime now = DateTime.Now;
        int hour = now.Hour;

        MorningPanel.SetActive(false);
        AfternoonPanel.SetActive(false);
        EveningPanel.SetActive(false);
        NightPanel.SetActive(false);

        if (hour >= 7 && hour < 12)
        {
            MorningPanel.SetActive(true);
        }
        else if (hour >= 12 && hour < 18)
        {
            AfternoonPanel.SetActive(true);
        }
        else if (hour >= 18 && hour < 22)
        {
            EveningPanel.SetActive(true);
        }
        else
        {
            NightPanel.SetActive(true);
        }
    }

    void UpdateUI()
    {
        //if (File.Exists(filePath))
        //{
        //    SaveManager.Instance.LoadData1();

        //    selectPanel.SetActive(false);

        //    startButton.SetActive(false);
        //}
        //else
        //{
        //    selectPanel.SetActive(true);

        //    startButton.SetActive(true);
        //}

        SaveManager.Instance.LoadData1();

        selectPanel.SetActive(true);

        startButton.SetActive(true);

        GameManager.Instance.playerInfoUI.UpdateInfo();
    }

    public void OnStartButtonClick()
    {
        //SaveManager.Instance.SaveData1();
        //SaveManager.Instance.LoadData1();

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
        //    UpdateUI();

#if UNITY_EDITOR
        // 에디터 모드일 때 → PlayMode 껐다 켜기
        EditorApplication.isPlaying = false;
        EditorApplication.delayCall += () =>
        {
            EditorApplication.isPlaying = true;
        };
#else
                        // 빌드 실행파일일 때 → exe 다시 실행하고 종료
                        string exePath = Application.dataPath.Replace("_Data", ".exe");
                        Process.Start(exePath);
                        Application.Quit();
#endif
    }
}
