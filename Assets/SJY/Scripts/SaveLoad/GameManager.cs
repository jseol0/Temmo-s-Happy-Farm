using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text money;
    public Text startTime;

    private void Start()
    {
        UpdateInfo();
    }

    public void MoneyUp()
    {
        SaveManager.Instance.nowPlayer.money += 10;
        UpdateInfo();
    }

    public void UpdateInfo()
    {
        money.text = "Money : " + SaveManager.Instance.nowPlayer.money.ToString();
        startTime.text = SaveManager.Instance.nowPlayer.startTime;
    }

    public void Save()
    {
        SaveManager.Instance.SaveData();
    }
}
