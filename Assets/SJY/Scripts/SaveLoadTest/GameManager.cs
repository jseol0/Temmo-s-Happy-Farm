using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text money;
    public Text startTime;
    public Text playTime;

    private void Start()
    {
        money.text = "Money : " + DataController.Instance.nowPlayer.money.ToString();
        startTime.text += DataController.Instance.nowPlayer.startTime;
        Debug.Log(startTime.text);
    }

    public void MoneyUp()
    {
        DataController.Instance.nowPlayer.money += 10;
        money.text = "Money : " + DataController.Instance.nowPlayer.money.ToString();
    }

    public void UpdateInfo()
    {
        money.text = "Money : " + DataController.Instance.nowPlayer.money.ToString();
        startTime.text += DataController.Instance.nowPlayer.startTime;
    }

    public void Save()
    {
        DataController.Instance.SaveData();
    }
}
