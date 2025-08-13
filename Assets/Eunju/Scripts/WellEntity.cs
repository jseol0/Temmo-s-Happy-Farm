using UnityEngine;

public class WellEntity : BuildingEntity
{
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