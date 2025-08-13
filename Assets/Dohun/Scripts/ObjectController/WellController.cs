using UnityEngine;

public class WellController : BuildingEntity
{
    protected override void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseMat = sr.material;
    }

    protected override void Initialize()
    {
        base.Initialize();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.AddWell(this.transform);
        }
    }

    public override void Destroy()
    {
        base.Destroy();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.RemoveWell(this.transform);
        }
    }
}
