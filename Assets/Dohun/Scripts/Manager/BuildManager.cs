using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class BuildManager : MonoBehaviour
{



    public static BuildManager Instance;

    [SerializeField] private PreviewController preview;
    [SerializeField] private GameObject destructionMarker;
    [SerializeField] private GameObject constructionField;
    [SerializeField] private float cellSize;
    [SerializeField] private FarmIconDisplay farmIconDisplay;

    private List<CowWaterTroughController> cowBuildings = new();
    private List<ChickenCoopController> chickenBuildings = new();
    private List<FruitTreeController> fruitTrees = new();
    private List<FarmController> farms = new();



    public int CowBuildingCount => cowBuildings.Count;

    private int cowCount;
    public int CowCount
    {
        get { return cowCount; }
        private set
        {
            cowCount = value;
            EventManager.Trigger<AnimalCountChanged>(new AnimalCountChanged(AnimalType.Cow, cowCount));
        }
    }
    public int ChickenBuildingCount => chickenBuildings.Count;
    private int chickenCount;
    public int ChickenCount
    {
        get { return chickenCount; }
        private set
        {
            chickenCount = value;
            EventManager.Trigger<AnimalCountChanged>(new AnimalCountChanged(AnimalType.Chicken, chickenCount));
        }
    }

    public int[] FarmCount = new int[4];
    public int[] FruitTreeCount = new int[4]; // apple, orange, pear, peach 순서

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 중복 방지
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }



    private void Start()
    {
        if (preview == null)
        {
            Debug.LogError("BuildManager의 Preview 설정 필요!!");
            return;
        }
        if (destructionMarker == null)
        {
            Debug.LogError("BuildManager의 DestructionMarker 설정 필요!! ");
        }
        if (constructionField == null)
        {
            Debug.LogError("BuildManager의 ConstructionField 설정 필요!! ");
        }
        preview.SetCellSize(cellSize);

        EventManager.AddListener<AnimalDestroyed>(OnAnimalDestroyed);
    }

    private void OnDestroy()
    {
        EventManager.RemoveListener<AnimalDestroyed>(OnAnimalDestroyed);
    }

    public PreviewController SetPreview(BuildingType type)
    {
        var data = Get(type);
        preview.SetPreview(data);
        return preview;
    }

    public void SetPreview(FruitType type)
    {
        BuildingType buildtype = type switch
        {
            FruitType.Apple => BuildingType.AppleTree,
            FruitType.Orange => BuildingType.OrangeTree,
            FruitType.Pear => BuildingType.PearTree,
            FruitType.Peach => BuildingType.PeachTree,
            _ => BuildingType.None
        };

        if (buildtype == BuildingType.None)
        {
            Debug.Log($"과일 타입애 매치되는 건물이 없음 (아직 사과나무만 만들어져있습니다)");
            return;
        }

        var data = Get(buildtype);
        preview.SetPreview(data);
    }

    public void CancelPreview()
    {
        if (preview.enabled)
            preview.TurnOff();
    }

    public ConstructionFieldController Build()
    {
        //
        if (!preview.gameObject.activeSelf || !preview.CanBuild())
        {
            return null;
        }
        BuildingType type = preview.buildingType;

        //type로 건섫
        var field = PoolManager.Instance.Get(constructionField);
        ConstructionFieldController controller = null;
        if (field.TryGetComponent<ConstructionFieldController>(out var fieldcontroller))
        {
            if (!GameManager.Instance.IsMoveBuildingMode)
                fieldcontroller.SetConstruction(type, preview.transform.position);
            else // 건물이동인경우는 
                fieldcontroller.SetConstructionFieldForMove(type, preview.transform.position);
            controller = fieldcontroller;
        }
        else
        {
            Debug.LogWarning("BuildManager의 ConstructionFieldController가 없습니다");
        }

        preview.TurnOff();

        return controller;
    }

    public ConstructionFieldController Build(out BuildingData buildingdata)
    {
        buildingdata = Get(preview.buildingType);
        return Build();
    }

    public ConstructionFieldController BuildConstructionFieldForMove(BuildingType type, Vector3 pos)
    {
        //type로 건섫
        var field = PoolManager.Instance.Get(constructionField);
        ConstructionFieldController controller = null;
        if (field.TryGetComponent<ConstructionFieldController>(out var fieldcontroller))
        {
            fieldcontroller.SetConstructionFieldForMove(type, pos);
            controller = fieldcontroller;
        }
        else
        {
            Debug.LogWarning("BuildManager의 ConstructionFieldController가 없습니다");
        }

        return controller;
    }

    private BuildingData Get(BuildingType type)
    {
        var data = DataManager.Instance.GetBuildingData(type);
        if (data == null)
            Debug.LogWarning($"{type} 건물의 데이터를 불러올 수 없습니다!");
        return data;
    }

    private bool TryAddBuildingToList<T>(GameObject go, List<T> list) where T : BuildingEntity
    {
        if (go.TryGetComponent<T>(out var comp))
        {
            // 건물이 농장인 경우 해당 크기의 FarmcCount[i] 수정
            if (comp is FarmController)
            {
                var farm = comp as FarmController;
                int farmSizeIndex = (int)farm.Size.x - 3;
                if (farmSizeIndex >= 0 && farmSizeIndex <= 3)
                {
                    FarmCount[farmSizeIndex]++;
                }
            }
            else if (comp is FruitTreeController)
            {
                var tree = comp as FruitTreeController;
                switch (tree.buildingData.type)
                {
                    case BuildingType.AppleTree:
                        FruitTreeCount[0]++;
                        break;
                    case BuildingType.OrangeTree:
                        FruitTreeCount[1]++;
                        break;
                    case BuildingType.PearTree:
                        FruitTreeCount[2]++;
                        break;
                    case BuildingType.PeachTree:
                        FruitTreeCount[3]++;
                        break;
                    default:
                        break;
                }
            }
            if (!list.Contains(comp)) list.Add(comp);

            UpdateBuildingCost(comp.buildingData);
            return true;
        }
        return false;
    }

    private bool TryRemoveBuildingFromList<T>(GameObject go, List<T> list) where T : BuildingEntity
    {
        if (go.TryGetComponent<T>(out var comp))
        {
            // 건물이 농장인 경우 해당 크기의 FarmcCount[i] 수정
            if (comp is FarmController)
            {
                var farm = comp as FarmController;
                int farmSizeIndex = (int)farm.Size.x - 3;
                if (farmSizeIndex >= 0 && farmSizeIndex <= 3)
                {
                    FarmCount[farmSizeIndex]--;
                }
            }
            else if (comp is FruitTreeController)
            {
                var tree = comp as FruitTreeController;
                switch (tree.buildingData.type)
                {
                    case BuildingType.AppleTree:
                        FruitTreeCount[0]--;
                        break;
                    case BuildingType.OrangeTree:
                        FruitTreeCount[1]--;
                        break;
                    case BuildingType.PearTree:
                        FruitTreeCount[2]--;
                        break;
                    case BuildingType.PeachTree:
                        FruitTreeCount[3]--;
                        break;
                    default:
                        break;
                }
            }
            list.Remove(comp);

            UpdateBuildingCost(comp.buildingData);
            return true;
        }
        return false;
    }

    public void AddBuildingList(GameObject go)
    {
        if (go == null) return;
        if (TryAddBuildingToList(go, cowBuildings)) return;
        if (TryAddBuildingToList(go, chickenBuildings)) return;
        if (TryAddBuildingToList(go, fruitTrees)) return;
        if (TryAddBuildingToList(go, farms)) return;
    }

    public void RemoveBuildingFromList(GameObject go)
    {
        if (go == null) return;
        if (TryRemoveBuildingFromList(go, cowBuildings)) return;
        if (TryRemoveBuildingFromList(go, chickenBuildings)) return;
        if (TryRemoveBuildingFromList(go, fruitTrees)) return;
        if (TryRemoveBuildingFromList(go, farms)) return;
    }

    public bool TryAddAnimal(BaseData inputData)
    {
        if (inputData is not AnimalData)
        {
            Debug.Log("동물이 아닌 데이터");
            return false;
        }

        var animalData = inputData as AnimalData;
        if (animalData.Type == AnimalType.Cow)
        {
            for (int i = 0; i < cowBuildings.Count; i++)
            {
                if (cowBuildings[i].TryAddCow())
                {
                    return true;
                }
            }
            Debug.Log("소 물통에 빈 자리 없음");
            return false;
        }
        else if (animalData.Type == AnimalType.Chicken)
        {
            for (int i = 0; i < chickenBuildings.Count; i++)
            {
                if (chickenBuildings[i].TryAddChicken())
                {
                    return true;
                }
            }
            Debug.Log("닭장에 빈 자리 없음");
            return false;
        }

        return false;
    }

    public void AddCow() => CowCount++;
    public void AddChicken() => ChickenCount++;


    private void OnAnimalDestroyed(AnimalDestroyed e)
    {
        switch (e.data.Type)
        {
            case AnimalType.Cow:
                CowCount--;
                break;
            case AnimalType.Chicken:
                ChickenCount--;
                break;
        }
    }

    /// <summary>
    /// 리스트 등록 테스트용
    /// </summary>
    public void PrintListCounts()
    {

        Debug.Log($"소 물통: {CowBuildingCount}");
        Debug.Log($"닭장: {ChickenBuildingCount}");
        Debug.Log($"과일나무: {fruitTrees.Count}");
        Debug.Log($"농장: {string.Join(", ", FarmCount)}");
    }

    private void Update()
    {
        // 테스트
        if (Input.GetKeyDown(KeyCode.P))
            PrintListCounts();
    }

    public BuildingDestructionMarker GetDestructionMarker()
    {
        return PoolManager.Instance.Get(destructionMarker).GetComponent<BuildingDestructionMarker>();
    }

    public (int gold, int crop, int tree) GetCostByCurrentNumber(BuildingData buildingData)
    {
        if (buildingData.IncrementalPriceData == null) return (0, 0, 0);

        int index = GetCurrentBuildingNumber(buildingData);



        return buildingData.IncrementalPriceData.GetCost(index);
    }

    public void UpdateBuildingCost(BuildingData buildingData)
    {
        if(buildingData.IncrementalPriceData ==null) return;
        (int gold, int crop, int tree) = GetCostByCurrentNumber(buildingData);

        buildingData.Cost[0] = gold;
        buildingData.Cost[1] = crop;
        buildingData.Cost[2] = tree;

        EventManager.Trigger(new BuildingCountChanged(buildingData));
    }

    public int GetCurrentBuildingNumber(BuildingData buildingData)
    {
        switch (buildingData.type)
        {
            case BuildingType.Farm_1:
                return FarmCount[0];
            case BuildingType.Farm_2:
                return FarmCount[1];
            case BuildingType.Farm_3:
                return FarmCount[2];
            case BuildingType.Farm_4:
                return FarmCount[3];
            case BuildingType.CowWaterTrough:
                return CowBuildingCount;
            case BuildingType.ChickenCoop:
                return ChickenBuildingCount;
            case BuildingType.AppleTree:
                return FruitTreeCount[0];
            case BuildingType.OrangeTree:
                return FruitTreeCount[1];
            case BuildingType.PearTree:
                return FruitTreeCount[2];
            case BuildingType.PeachTree:
                return FruitTreeCount[3];
            default:
                return 0;
        }
    }

    public FarmIconDisplay GetFarmIconDisplay() => farmIconDisplay;
}
