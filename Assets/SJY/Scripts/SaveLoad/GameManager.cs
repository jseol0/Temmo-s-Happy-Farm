using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI cropPoint;
    public TextMeshProUGUI treePoint;
    public TextMeshProUGUI gold;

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
        SaveManager.Instance.nowPlayer.isSaved = true;
        SaveManager.Instance.SaveData1();

        //Debug.Log(SaveManager.Instance.nowPlayer.achievementProgresses[0].achievementName);
    }

    public void addGold()
    {
        SaveManager.Instance.nowPlayer.gold += 10;
        UpdateInfo();
    }
}
