using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class BuildManager : MonoBehaviour
{



    public static BuildManager Instance;
    
    [SerializeField] private PreviewController preview;
    [SerializeField] private float cellSize;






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

    public void CancelPreview()
    {
        preview.TurnOff();
    }

    public void Build(BuildingType type)
    {
        var data = Get(type);
        
        //data로 건섫
            

    }

    private BuildingData Get(BuildingType type)
    {
        var data = DataManager.Instance.GetBuildingData(type);
        if (data == null)
            Debug.LogWarning($"{type} 건물의 데이터를 불러올 수 없습니다!");
        return data;
    }
}
