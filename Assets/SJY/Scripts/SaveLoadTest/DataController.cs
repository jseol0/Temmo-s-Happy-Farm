using UnityEngine;
using System.IO;
using System;

//1. 저장할 데이터 생성
//2. 데이터를 제이슨으로 변환
//3. 제이슨을 외부에 파일로 저장

//1. 외부에 저장된 제이슨을 가져옴
//2. 제이슨을 데이터로 변환
//3. 데이터를 사용

public class PlayerData
{
    public int money = 10;
    public int playTime;
    public string startTime;
    //아이템 정보, 설치된 건물 정보 등등
}

public class DataController : MonoBehaviour
{
    public static DataController Instance;

    public PlayerData nowPlayer = new PlayerData();

    public string path;
    public int nowSlot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 중복 방지
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        path = Application.persistentDataPath + "/";
        print(path);
    }

    public void SaveData()
    {
        string data = JsonUtility.ToJson(nowPlayer);
        File.WriteAllText(path + nowSlot.ToString(), data);
    }

    public void LoadData()
    {
        string data = File.ReadAllText(path + nowSlot.ToString());
        nowPlayer = JsonUtility.FromJson<PlayerData>(data);
    }

    public void DataClear()
    {
        nowSlot = -1;
        nowPlayer = new PlayerData();
    }

    public void DeleteAllSaves()
    {
        for (int i = 0; i < 3; i++)
        {
            string filePath = path + i.ToString();
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}

