using System.Collections.Generic;
using UnityEngine;

public class PotionDataManager : MonoBehaviour
{
    public static PotionDataManager Instance { get; private set; }

    [Header("모든 포션 데이터 (ScriptableObject)")]
    [SerializeField] private List<PotionData> potionDataList = new List<PotionData>();

    private Dictionary<int, PotionData> potionDataDict = new Dictionary<int, PotionData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
        PotionUnlockData.Initialize();
    }

    private void Initialize()
    {
        potionDataDict.Clear();
        foreach (var potion in potionDataList)
        {
            if (!potionDataDict.ContainsKey(potion.index))
                potionDataDict.Add(potion.index, potion);
            else
                Debug.LogWarning($"중복된 포션 인덱스 발견: {potion.index}");
        }
    }

    public PotionData GetPotionData(int index)
    {
        if (potionDataDict.TryGetValue(index, out var data))
            return data;

        Debug.LogWarning($"PotionDataManager: 포션 인덱스 {index} 데이터가 없습니다.");
        return null;
    }

    public List<PotionData> GetAllPotions() => potionDataList;
}
