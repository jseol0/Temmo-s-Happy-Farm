using UnityEngine;

public enum DataType
{
    BuildingData,
    CropData,
    FruitData,
    AnimalData,
    AnimalItemData,
}
public class BaseData : ScriptableObject
{
    [Header("공통 데이터")]
    public DataType DataType;
    public int index;
    public string NameString;
    public string DescriptionString;
    //{Gold, Crop, Tree}
    public float[] Cost = new float[3];
    public float SellPrice;
    public Sprite Icon;
}
