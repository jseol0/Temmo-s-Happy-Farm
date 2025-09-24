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

public struct TaskEnquedToWellOrStorage
{
    public Transform WellTransform;
    public CharacterController Character;

    public TaskEnquedToWellOrStorage(Transform wellTransform, CharacterController character)
    {
        this.WellTransform = wellTransform;
        this.Character = character;
    }
}

public struct TaskCompletedWellOrStorage
{
    public CharacterController Character;

    public TaskCompletedWellOrStorage(CharacterController character)
    { this.Character = character; }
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

public struct BuildingCountChanged
{
    public BuildingData data;

    public BuildingCountChanged(BuildingData data)
    { this.data = data; }
}

public struct AnimalDestroyed
{
    public AnimalData data;

    public AnimalDestroyed(AnimalData data) { this.data = data; }
}

public struct AnimalCountChanged
{
    public AnimalType Type;
    public int Count;

    public AnimalCountChanged(AnimalType type, int count)
    {
        this.Type = type;
        this.Count = count;
    }
}