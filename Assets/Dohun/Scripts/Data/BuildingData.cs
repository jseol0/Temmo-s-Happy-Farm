using UnityEngine;

public enum BuildingType
{
    Farm,
    Well,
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
        //    if(ItemType != ItemDataType.Building)
        //    {
        //        ItemType = ItemDataType.Building;
        //        UnityEditor.EditorUtility.SetDirty(this);
        //    }
    }
#endif
}

