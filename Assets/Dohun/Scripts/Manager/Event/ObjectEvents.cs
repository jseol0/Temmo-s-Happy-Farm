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
    public int index;
    public int newCount;
}

public struct CropCountChanged
{
    public int index;
    public int newCount;
}

public struct FruitCountChanged
{
    public int index;
    public int newCount;
}

public struct AnimalItemCountChanged
{
    public int index;
    public int newCount;
}

public struct PotionCountChanged
{
    public int index;
    public int newCount;
}