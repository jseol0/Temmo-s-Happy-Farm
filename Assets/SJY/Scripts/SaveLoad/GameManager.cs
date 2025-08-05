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
        SaveManager.Instance.SaveData1();
    }
}
