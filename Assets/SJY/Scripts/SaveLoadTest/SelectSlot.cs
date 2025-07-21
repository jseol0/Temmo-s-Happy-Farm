using System;
using System.IO;
using TMPro;
using UnityEngine;

public class SelectSlot : MonoBehaviour
{
    public GameObject info;
    public GameObject panel;
    public TextMeshProUGUI[] slotText;

    bool[] saveFile = new bool[3];

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            if (File.Exists(DataController.Instance.path + $"{i}"))
            {
                saveFile[i] = true;
                DataController.Instance.nowSlot = i;
                DataController.Instance.LoadData();
                slotText[i].text = DataController.Instance.nowPlayer.startTime;
            }
            else
            {
                slotText[i].text = "Empty Slot";
            }
        }
        DataController.Instance.DataClear();
    }

    public void Slot(int number)
    {
        DataController.Instance.nowSlot = number;

        if (saveFile[number])
        {
            DataController.Instance.LoadData();
            GoGame();
        }
        else
        {
            GoGame();
        }
    }

    public void GoGame()
    {
        if (!saveFile[DataController.Instance.nowSlot])
        {
            DateTime startTime = DateTime.Now;
            DataController.Instance.nowPlayer.startTime = startTime.ToString("yyyy-MM-dd HH:mm:ss");
            DataController.Instance.SaveData();
        }
        panel.SetActive(false);
        info.SetActive(true);
    }
}
