using UnityEngine;
using System.IO;
using System.Linq;
using System;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerData nowPlayer;
    public string path;

    public event Action<PlayerData> OnPlayerDataLoaded;

    // 🔹 지역 해금 상태를 SaveManager가 단일 소스로 관리
    private readonly HashSet<int> unlockedRegionIds = new HashSet<int>();
    public event Action OnRegionUnlocksChanged; // (옵션) UI/Zone 반영용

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

    // =========================
    // 🔸 regionId 전용 공개 API
    // =========================

    public bool IsRegionUnlocked(int regionId) => unlockedRegionIds.Contains(regionId);

    /// <summary>해금 시도(새로 추가되면 true)</summary>
    public bool TryUnlockRegion(int regionId)
    {
        if (regionId == 0) { Debug.LogError("[SaveManager] regionId=0 금지"); return false; }
        if (unlockedRegionIds.Add(regionId))
        {
            OnRegionUnlocksChanged?.Invoke();
            return true;
        }
        return false;
    }

    /// <summary>해금 취소(삭제). 실제 게임에선 잘 쓰지 않지만 디버그용 제공</summary>
    public bool RemoveUnlockedRegion(int regionId)
    {
        if (unlockedRegionIds.Remove(regionId))
        {
            OnRegionUnlocksChanged?.Invoke();
            return true;
        }
        return false;
    }

    /// <summary>모든 지역 해금 초기화</summary>
    public void ClearAllUnlockedRegions()
    {
        if (unlockedRegionIds.Count == 0) return;
        unlockedRegionIds.Clear();
        OnRegionUnlocksChanged?.Invoke();
    }

    /// <summary>현재 해금 목록(읽기용)</summary>
    public IReadOnlyCollection<int> GetUnlockedRegionsReadonly() => unlockedRegionIds;

    // =========================
    // 🔸 Save / Load
    // =========================

    public void SaveData1()
    {
        Debug.Log("Save");

        SaveFileData saveFile = new SaveFileData();

        // 캐릭터 데이터 저장 로직
        nowPlayer.characterDataList.Clear();
        var charactersToSave = FindObjectsOfType<CharacterController>();

        foreach (var character in charactersToSave)
        {
            nowPlayer.characterDataList.Add((CharacterData)character.CaptureState());
        }

        saveFile.playerData = nowPlayer;
        saveFile.kettleData = (KettleSaveData)KettleController.Instance.CaptureState();

        // 🔹 지역 해금 상태 저장
        saveFile.unlockedRegionIds = unlockedRegionIds.OrderBy(x => x).ToList();

        // 동적 오브젝트 저장 (기존 로직)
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

            // 🔹 새 게임 — 지역 해금 초기화 및 지도 숨기기
            ClearAllUnlockedRegions();
            ZoneManager.Instance?.ResetAllZonesAndApply(GetUnlockedRegionsReadonly());

            AchievementManager.Instance?.LoadAchievements();
            Debug.LogWarning("Save file not found: " + file);

            OnPlayerDataLoaded?.Invoke(nowPlayer);
            return;
        }

        string json = File.ReadAllText(file);
        SaveFileData saveFile = JsonUtility.FromJson<SaveFileData>(json);

        nowPlayer = saveFile.playerData ?? new PlayerData();

        if (saveFile.kettleData != null)
            KettleController.Instance.RestoreState(saveFile.kettleData);

        // 캐릭터 데이터 로드
        var charactersToLoad = FindObjectsOfType<CharacterController>(true);
        foreach (var character in charactersToLoad)
        {
            CharacterData data = nowPlayer.characterDataList
                .FirstOrDefault(d => d.characterID == character.GetUniqueID());

            if (data != null)
            {
                character.RestoreState(data);
            }
        }

        // 동적 오브젝트 정리
        foreach (var obj in FindObjectsOfType<MonoBehaviour>().OfType<IDynamicSpawned>())
            Destroy(((MonoBehaviour)obj).gameObject);

        // 🔹 지역 해금 상태 로드
        unlockedRegionIds.Clear();
        if (saveFile.unlockedRegionIds != null)
            foreach (var id in saveFile.unlockedRegionIds) unlockedRegionIds.Add(id);

        // 🔹 지도 반영(전부 숨기고, 해금 목록만 드러내기)
        ZoneManager.Instance?.ResetAllZonesAndApply(GetUnlockedRegionsReadonly());

        // 동적 오브젝트 복원 (기존 로직)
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
        OnRegionUnlocksChanged?.Invoke(); // (옵션) UI 갱신 용
    }

    public void DeleteSave()
    {
        Debug.Log("Delete Save");

        string filePath = path + "0";
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        // 🔹 지역 해금 초기화 + 지도 숨기기
        ClearAllUnlockedRegions();
        ZoneManager.Instance?.ResetAllZonesAndApply(GetUnlockedRegionsReadonly());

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
