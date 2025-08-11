using UnityEngine;

public class ItemData : BaseData
{
    [Header("아이템 공통 데이터")]
    public int MaxStackSize;
    public Sprite droppedSprite;
    public GameObject Prefab;
}
