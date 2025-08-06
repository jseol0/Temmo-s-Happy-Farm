using UnityEngine;

public class DroppedItemController : PoolableObject
{
    private SpriteRenderer sr;
    private DroppedItemData data;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }



    public void SetUp(DroppedItemData data, Vector3 pos)
    {
        this.data = data;

        transform.position = pos;

        sr.sprite = data.ItemSprite;
        sr.enabled = true;

        // 드랍된 아이템 줍기 task 등록 
    }

    public DroppedItemData PickUp()
    {
        Release();
        return data;
    }

    public override void OnReuse()
    {
        base.OnReuse();

        sr.enabled = false;
        data = null;
    }
}
