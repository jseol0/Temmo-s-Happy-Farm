using UnityEngine;

public enum DroppedItemType
{
    None,
    Egg,
    Milk,
}

[CreateAssetMenu(menuName = "Data/DroppedItem")]
public class DroppedItemData : ItemData, IDataWithKey<DroppedItemType>
{
    [Header("드랍된 아이템 데이터")]
    public DroppedItemType Type;
    public Sprite ItemSprite;
    public GameObject Prefab;

    public DroppedItemType GetKey()
    {
        return Type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        //if (DataType != DataType.DroppedItemData)
        //{
        //    DataType = DataType.DroppedItemData;
        //    UnityEditor.EditorUtility.SetDirty(this);
        //}
    }
#endif

}
