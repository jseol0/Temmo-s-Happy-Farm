using UnityEngine;

public class BuildingDestructionMarker : PoolableObject
{
    protected override void OnEnable()
    {
        base.OnEnable();
    }

    public override void OnRelease()
    {
        base.OnRelease();

        transform.localScale = Vector3.one;
    }

    public void AttachMarker(BuildingEntity entity)
    {
        Debug.Log("°Ç¹° ÆÄ±« ¸¶Å© ºÎÂø");
        transform.localScale = Vector3.one * (entity.Size.x / 2);
        transform.position = entity.transform.position;
        gameObject.SetActive (true);
    }

    public void DetachMarker()
    {
        Release();
    }
}
