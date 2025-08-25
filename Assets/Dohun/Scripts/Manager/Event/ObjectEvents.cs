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