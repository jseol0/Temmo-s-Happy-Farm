using System.Collections.Generic;
using UnityEngine;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 각종 아이템들에 대한 데이터를 딕셔너리로 관리하는 매니저
/// 
/// 데이터 타입이 추가될 때 해야 할 일
/// 1. List<T> TDataList 추가
/// 2. DataTable<Tkey,TData> TDataTable 추가
/// 3. string TPath 추가
/// 4. InitializeAllDataTable 안에 해당 테이블 이니셜라이즈
/// 5. LoadAllDataList 안에 리스트에 CustomLoadAssetFromPath<T> 하기
/// 6. BaseData.cs에 DataType enum에 추가 
/// 7. GetData 메서드 추가하기
/// </summary>
/// 
public class DataManager : MonoBehaviour
{

    public static DataManager Instance;


    [SerializeField] private List<BuildingData> buildingDataList;
    [SerializeField] private List<CropData> cropDataList;
    [SerializeField] private List<FruitData> fruitDataList;
    [SerializeField] private List<AnimalData> animalDataList;
    [SerializeField] private List<AnimalItemData> animalItemDataList;
    [SerializeField] private List<PotionData> potionDataList;   //포션 추가

    private readonly DataTable<BuildingType, BuildingData> buildingDataTable = new();
    private readonly DataTable<CropType, CropData> cropDataTable = new();
    private readonly DataTable<FruitType, FruitData> fruitDataTable = new();
    private readonly DataTable<AnimalType, AnimalData> animalDataTable = new();
    private readonly DataTable<AnimalItemType, AnimalItemData> animalItemDataTable = new();
    private readonly DataTable<PotionType, PotionData> potionDataTable = new(); // 포션 추가

#if UNITY_EDITOR
    [SerializeField] private string buildingPath = "Assets/Dohun/Data/BuildingData";
    [SerializeField] private string cropPath = "Assets/Dohun/Data/CropData";
    [SerializeField] private string fruitPath = "Assets/Dohun/Data/FruitData";
    [SerializeField] private string animalPath = "Assets/Dohun/Data/AnimalData";
    [SerializeField] private string animalItemPath = "Assets/Dohun/Data/AnimalItemData";
    [SerializeField] private string potionPath = "Assets/Dohun/Data/PotionData"; // 포션 추가
#endif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 중복 방지
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAllDataTable();
    }

    private void InitializeAllDataTable()
    {
        buildingDataTable.Initialize(buildingDataList);
        cropDataTable.Initialize(cropDataList);
        fruitDataTable.Initialize(fruitDataList);
        animalDataTable.Initialize(animalDataList);
        animalItemDataTable.Initialize(animalItemDataList);
        potionDataTable.Initialize(potionDataList); //포션 추가
    }

#if UNITY_EDITOR
    public void LoadAllDataList()
    {
        // 건물 데이터
        buildingDataList = CustomLoadAssetFromPath<BuildingData>(buildingPath);
        // 작물 데이터
        cropDataList = CustomLoadAssetFromPath<CropData>(cropPath);
        // 과일 데이터
        fruitDataList = CustomLoadAssetFromPath<FruitData>(fruitPath);
        // 동물 데이터
        animalDataList = CustomLoadAssetFromPath<AnimalData>(animalPath);
        // 드랍된 아이템 데이터
        animalItemDataList = CustomLoadAssetFromPath<AnimalItemData>(animalItemPath);
        // 포션 데이터
        potionDataList = CustomLoadAssetFromPath<PotionData>(potionPath);

    }

    private List<T> CustomLoadAssetFromPath<T>(string path) where T : UnityEngine.Object
    {
        List<T> list = new();
        list = AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { path })
    .Select(guid => AssetDatabase.LoadAssetAtPath<T>(
        AssetDatabase.GUIDToAssetPath(guid))).ToList();

        return list;
    }
#endif

    public BuildingData GetBuildingData(BuildingType type)
    {
        BuildingData data;
        if (buildingDataTable.TryGetData(type, out data))
            return data;

        Debug.LogWarning($"{type} : 형태의 건물이 없습니다.");
        return null;
    }

    public List<BuildingData> GetBuildingDataList() => buildingDataList;

    public CropData GetCropData(CropType type)
    {
        CropData data;
        if (type == CropType.nothing) return null;

        if (cropDataTable.TryGetData(type, out data))
            return data;

        Debug.LogWarning($"{type} : 형태의 작물이 없습니다.");
        return null;
    }

    public List<CropData> GetCropDataList() => cropDataList;

    public FruitData GetFruitData(FruitType type)
    {
        FruitData data;
        if (fruitDataTable.TryGetData(type, out data))
            return data;

        Debug.LogWarning($"{type} : 형태의 과일이 없습니다.");
        return null;
    }
    public List<FruitData> GetFruitDataList() => fruitDataList;

    public AnimalData GetAnimalData(AnimalType type)
    {
        AnimalData data;
        if (animalDataTable.TryGetData(type, out data))
            return data;

        Debug.LogWarning($"{type} : 형태의 동물이 없습니다.");
        return null;
    }
    public List<AnimalData> GetAnimalDataList() => animalDataList;


    public AnimalItemData GetAnimalItemData(AnimalItemType type)
    {
        AnimalItemData data;
        if (animalItemDataTable.TryGetData(type, out data))
            return data;

        Debug.LogWarning($"{type} : 형태의 드랍된 아이템이 없습니다.");
        return null;
    }
    public List<AnimalItemData> GetAnimalItemDataList() => animalItemDataList;

    //포션 데이터 추가
    public PotionData GetPotionDataList(PotionType type)
    {
        PotionData data;
        if (potionDataTable.TryGetData(type, out data))
            return data;

        Debug.LogWarning($"{type} : 형태의 포션이 없습니다.");
        return null;
    }
    public List<PotionData> GetPotionDataList() => potionDataList;

    public BuildingData GetBuildingDataByFruitType(FruitType type)
    {
        switch(type)
        {
            case FruitType.Apple:
                return GetBuildingData(BuildingType.AppleTree);
            case FruitType.Orange:
                return GetBuildingData(BuildingType.OrangeTree);
            case FruitType.Pear:
                return GetBuildingData(BuildingType.PearTree);
            case FruitType.Peach:
                return GetBuildingData(BuildingType.PeachTree);
            default: return null;
        }
    }

}
