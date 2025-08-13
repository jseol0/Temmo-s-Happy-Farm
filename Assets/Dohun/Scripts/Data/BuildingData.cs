using UnityEngine;

public enum BuildingType
{ 
    Well,
    Farm,
    AppleTree,
    ChickenCoop,
    CowWaterTrough,
    Storage,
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

