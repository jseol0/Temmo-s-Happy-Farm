using UnityEngine;

public enum BuildingType
{
    Farm,
    Well,
}

[CreateAssetMenu(menuName = "Building/BuildingData")]
public class BuildingData : ItemDataParent, IDataWithKey<BuildingType>
{
    [Header("건물 데이터")]
    public BuildingType type;
    public Vector2 Size;
    public float BuildTime;
    public GameObject Prefab;

    public BuildingType GetKey()
    {
        return type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if(ItemType != ItemDataType.Building)
        {
            ItemType = ItemDataType.Building;
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif
}

