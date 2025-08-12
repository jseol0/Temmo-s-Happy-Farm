using UnityEngine;

public struct CropHarvestReady
{
    FarmController farm;
}

public struct WateredTrough
{
    public GameObject Trough;
    
    public WateredTrough(GameObject Trough)
    {
        this.Trough = Trough;
    }
}

public struct EndCropModeEvent
{

}