using UnityEngine;

public enum DataType
{
    BuildingData,
    CropData,
    FruitData,
    AnimalData,
    AnimalItemData,
    PotionData, //포션 데이터 추가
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

    private void OnEnable()
    {
        if(this is BuildingData)
        {
            BuildingData build = this as BuildingData;
            if(build.IncrementalPriceData != null)
            {
                (int gold, int crop, int tree) = build.IncrementalPriceData.GetCost(0);
                Cost[0] = gold;
                Cost[1] = crop;
                Cost[2] = tree;
            }
        }
        if (this is AnimalData)
        {
            AnimalData animal = this as AnimalData;
            if (animal.IncrementalPriceData != null)
            {
                (int gold, int crop, int tree) = animal.IncrementalPriceData.GetCost(0);
                Cost[0] = gold;
                Cost[1] = crop;
                Cost[2] = tree;
            }
        }
    }
}
