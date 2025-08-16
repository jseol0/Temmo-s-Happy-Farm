using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class BuildManager : MonoBehaviour
{



    public static BuildManager Instance;
    
    [SerializeField] private PreviewController preview;
    [SerializeField] private GameObject constructionField;
    [SerializeField] private float cellSize;

    private List<CowWaterTroughController> cowBuildings = new();
    private List<ChickenCoopController> chickenBuildings = new();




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
        if(preview == null)
        {
            Debug.LogError("BuildManager의 Preview 설정 필요!!");
            return;
        }
        preview.SetCellSize(cellSize);
    }


    public void SetPreview(BuildingType type)
    {
        var data = Get(type);
        preview.SetPreview(data);
    }

    public void SetPreview(FruitType type)
    {
        BuildingType buildtype = type switch
        {
            FruitType.Apple => BuildingType.AppleTree,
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
        preview.TurnOff();
    }

    public void abcd(BuildingType type)
    {

    }

    public void Build()
    {
        //
        if(!preview.gameObject.activeSelf || !preview.CanBuild())
        {
            return;
        }
        BuildingType type = preview.buildingType;

        //type로 건섫
        var field = PoolManager.Instance.Get(constructionField);
        if (field.TryGetComponent<ConstructionFieldController>(out var fieldController))
        {
            fieldController.SetConstruction(type, preview.transform.position);
        }
        else
        {
            Debug.LogWarning("BuildManager의 ConstructionFieldController가 없습니다");
        }

        preview.TurnOff();
    }

    private BuildingData Get(BuildingType type)
    {
        var data = DataManager.Instance.GetBuildingData(type);
        if (data == null)
            Debug.LogWarning($"{type} 건물의 데이터를 불러올 수 없습니다!");
        return data;
    }

    public void AddAnimalBuildling(GameObject go)
    {
        if (go.TryGetComponent<CowWaterTroughController>(out var cow))
        {
            cowBuildings.Add(cow);
        }
        else if (go.TryGetComponent<ChickenCoopController>(out var chicken))
        {
            chickenBuildings.Add(chicken);
        }
        else
            Debug.Log("추가하려는 건물이 AnimalBuilding이 아님");
    }

    public bool TryAddAnimal(BaseData inputData)
    {
        if (inputData is not AnimalData)
        {
            Debug.Log("동물이 아닌 데이터");
            return false;
        }

        var animalData = inputData as AnimalData;
        if(animalData.Type == AnimalType.Cow)
        {
            for (int i = 0; i < cowBuildings.Count; i++)
            {
                if (cowBuildings[i].TryAddCow())
                    return true;
            }
            Debug.Log("소 물통에 빈 자리 없음");
            return false;
        }
        else if (animalData.Type == AnimalType.Chicken)
        {
            for(int i = 0; i < chickenBuildings.Count; i++)
            {
                if (chickenBuildings[i].TryAddChicken())
                    return true;
            }
            Debug.Log("닭장에 빈 자리 없음");
            return false;
        }

        return false;
    }
}
