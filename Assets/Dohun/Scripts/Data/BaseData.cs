using UnityEngine;

public class BaseData : ScriptableObject
{
    [Header("공통 데이터")]
    public int index;
    public string NameString;
    public string DescriptionString;
    public float Cost;
    public float SellPrice;
    public Sprite Icon;
}
