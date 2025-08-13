using UnityEngine;

public class StorageEntity : BuildingEntity
{
    protected override void Initialize()
    {
        base.Initialize();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.AddStorage(this.transform);
        }
    }

    public override void Destroy()
    {
        base.Destroy();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.RemoveStorage(this.transform);
        }
    }
}