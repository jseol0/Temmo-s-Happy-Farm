using UnityEngine;
using System.IO;

public class PlayerData
{
    public int money = 10;
    public int playTime;
    public string startTime;
    //아이템 정보, 설치된 건물 정보 등등
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerData nowPlayer = new PlayerData();

    public string path;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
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
        File.WriteAllText(path + "0", data);
    }

    public void LoadData()
    {
        string data = File.ReadAllText(path + "0");
        nowPlayer = JsonUtility.FromJson<PlayerData>(data);
    }

    public void DeleteSave()
    {
        string filePath = path + "0";
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public void DataClear()
    {
        nowPlayer = new PlayerData();
    }
}
