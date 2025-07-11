using UnityEngine;

public enum ItemDataType
{
    Building,
    Crop,
}
public class ItemDataParent : ScriptableObject
{
    [Header("아이템 공통 데이터")]
    public ItemDataType ItemType;
    public int index;
    public string Name;
    public string Tooltip;
    public float Cost;
    public float SellPrice;
    public Sprite Icon;
}
