using UnityEngine;

public enum BuildingType
{ 
    Well,
    Farm_1,
    Farm_2,
    Farm_3,
    Farm_4,
    Storage,
    ChickenCoop,
    CowWaterTrough,
    AppleTree,
    OrangeTree,
    PearTree,
    PeachTree,
    None,
}

[CreateAssetMenu(menuName = "Data/BuildingData")]
public class BuildingData : BaseData, IDataWithKey<BuildingType>
{
    [Header("건물 데이터")]
    public bool IsTrigger_Collider;
    public BuildingType type;
    public float BuildTime;
    public GameObject Prefab;
    public IncrementalPriceData IncrementalPriceData;

    public BuildingType GetKey()
    {
        return type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (DataType != DataType.BuildingData)
        {
            DataType = DataType.BuildingData;
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif
}

