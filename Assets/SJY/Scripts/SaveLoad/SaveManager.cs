using UnityEngine;
using System.IO;
using System.Linq;
using System;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerData nowPlayer;

    public string path;

    public event Action<PlayerData> OnPlayerDataLoaded;

    private void Awake()
    {
        Debug.Log("SaveManager Awake");

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        path = Application.persistentDataPath + "/";
        Debug.Log("Save Path: " + path);

        if (nowPlayer == null)
            nowPlayer = new PlayerData();
    }

    public void SaveData1()
    {
        Debug.Log("Save");

        SaveFileData saveFile = new SaveFileData();
        saveFile.playerData = nowPlayer;
        saveFile.kettleData = (KettleSaveData)KettleController.Instance.CaptureState();

        var saveables = FindObjectsOfType<MonoBehaviour>().OfType<ISaveable>()
            .Where(s => s is IDynamicSpawned);

        foreach (var saveable in saveables)
        {
            var mono = (MonoBehaviour)saveable;
            var dynamic = (IDynamicSpawned)saveable;

            var data = new DynamicObjectSaveData()
            {
                prefabName = dynamic.GetPrefabName(),
                uniqueID = saveable.GetUniqueID(),
                position = mono.transform.position,
                stateJson = JsonUtility.ToJson(saveable.CaptureState())
            };

            saveFile.dynamicObjects.Add(data);
        }

        string json = JsonUtility.ToJson(saveFile, true);
        File.WriteAllText(path + "0", json);
    }

    public void LoadData1()
    {
        Debug.Log("Load");

        string file = path + "0";
        if (!File.Exists(file))
        {
            nowPlayer = new PlayerData();

            AchievementManager.Instance?.LoadAchievements();
            Debug.LogWarning("Save file not found: " + file);

            OnPlayerDataLoaded?.Invoke(nowPlayer);

            return;
        }

        string json = File.ReadAllText(file);
        SaveFileData saveFile = JsonUtility.FromJson<SaveFileData>(json);

        nowPlayer = saveFile.playerData;
        if (nowPlayer == null)
            Debug.LogWarning("Player data is null after loading.");
        if (saveFile.kettleData != null)
            KettleController.Instance.RestoreState(saveFile.kettleData);

        foreach (var obj in FindObjectsOfType<MonoBehaviour>().OfType<IDynamicSpawned>())
        {
            Destroy(((MonoBehaviour)obj).gameObject);
        }

        // 여기서 풀매니저의 비활성 오브젝트 정리하기


        Debug.Log("IDynamicSpawned count: " + FindObjectsOfType<MonoBehaviour>().Count(m => m is IDynamicSpawned));

        // 오브젝트 생성 및 복원
        foreach (var data in saveFile.dynamicObjects)
        {
            Debug.Log($"{data.prefabName} 생성중");
            GameObject obj = DynamicObjectFactory.Instance.Create(data.prefabName, data.position);
            if (obj.TryGetComponent<ISaveable>(out var saveable))
            {
                if (saveable is IDynamicSpawned dyn)
                    dyn.SetUniqueID(data.uniqueID);

                var stateObj = JsonUtility.FromJson(data.stateJson, saveable.CaptureState().GetType());
                saveable.RestoreState(stateObj);
            }
        }

        AchievementManager.Instance?.LoadAchievements();

        OnPlayerDataLoaded?.Invoke(nowPlayer);
    }

    public void DeleteSave()
    {
        Debug.Log("Delete Save");

        string filePath = path + "0";
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        AchievementManager.Instance.achievementProgresses.Clear();
        UnlockManager.Instance.ResetAllCharacters();
        TaskManager.Instance.ClearAllTasks();

        CharacterController[] allCharacters = FindObjectsOfType<CharacterController>();
        foreach (var character in allCharacters)
        {
            character.ResetCharacterState();
        }

        foreach (var obj in FindObjectsOfType<MonoBehaviour>().OfType<IDynamicSpawned>())
        {
            //Destroy(((MonoBehaviour)obj).gameObject);
            DestroyImmediate(((MonoBehaviour)obj).gameObject);
        }
        PoolManager.Instance.ResetPool();
        KettleController.Instance.ResetState();

        DataClear();

        SaveData1();
    }

    public void DataClear()
    {
        nowPlayer = new PlayerData();

        OnPlayerDataLoaded?.Invoke(nowPlayer);
    }
}
