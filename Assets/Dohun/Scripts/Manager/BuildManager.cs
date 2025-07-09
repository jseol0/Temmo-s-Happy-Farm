using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class BuildManager : MonoBehaviour
{



    public static BuildManager Instance
    {
        get
        {
            instance = FindFirstObjectByType<BuildManager>();
            if (instance == null)
            {
                GameObject obj = new GameObject("BuildManager");
                instance = obj.AddComponent<BuildManager>();
                DontDestroyOnLoad(obj);
            }
            return instance;
        }
    }
    private static BuildManager instance;

    [SerializeField] private PreviewController preview;
    [SerializeField] private List<BuildingData> buildingDataList;
    [SerializeField] private float cellSize;
    private Dictionary<BuildingType, BuildingData> buildingDataDic = new();






    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        foreach (var data in buildingDataList)
        {
            if (!buildingDataDic.ContainsKey(data.type))
            {
                buildingDataDic.Add(data.type, data);
            }
            else
            {
                Debug.Log($"중복된 BuildingType! {data.type}");
            }
        }
    }


#if UNITY_EDITOR
    private void OnValidate()
    {
        buildingDataList = UnityEditor.AssetDatabase.FindAssets("t:BuildingData", new[] { "Assets/Dohun/BuildingData" })
            .Select(guid => UnityEditor.AssetDatabase.LoadAssetAtPath<BuildingData>(
                UnityEditor.AssetDatabase.GUIDToAssetPath(guid))).ToList();
    }
#endif


    private void Start()
    {
        if(preview == null)
        {
            Debug.LogError("BuildManager의 Preview 설정 필요!!");
            return;
        }
        preview.SetCellSize(cellSize);
    }

    private BuildingData GetBuildingData(BuildingType type)
    {
        if(!buildingDataDic.TryGetValue(type, out var data))
        {
            Debug.Log("해당 타입의 건물이 없습니다!");
        }
        return data;
    }

    public void SetPreview(BuildingType type)
    {
        var data = GetBuildingData(type);
        preview.SetPreview(data);
    }

    public void CancelPreview()
    {
        preview.TurnOff();
    }

    public void Build(BuildingType type)
    {
        var data = GetBuildingData(type);
        
        //data로 건섫
            

    }
}
