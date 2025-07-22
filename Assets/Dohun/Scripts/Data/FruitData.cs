using UnityEngine;

public enum FruitType
{
    Apple,
    Orange,
    Peach,
    Pear,
}
[CreateAssetMenu(menuName = "Data/FruitData")]
public class FruitData : ItemData, IDataWithKey<FruitType>
{
    [Header("과일 데이터")]
    public FruitType type;
    public float TimeToGrow;

    public FruitType GetKey()
    {
        return type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (DataType != DataType.FruitData)
        {
            DataType = DataType.FruitData;
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif
}
