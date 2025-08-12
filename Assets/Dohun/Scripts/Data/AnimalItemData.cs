using UnityEngine;

public enum AnimalItemType
{
    None,
    Egg,
    Milk,
}

[CreateAssetMenu(menuName = "Data/AnimalItem")]
public class AnimalItemData : ItemData, IDataWithKey<AnimalItemType>
{
    [Header("드랍된 아이템 데이터")]
    public AnimalItemType Type;

    public AnimalItemType GetKey()
    {
        return Type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (DataType != DataType.AnimalItemData)
        {
            DataType = DataType.AnimalItemData;
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif

}
