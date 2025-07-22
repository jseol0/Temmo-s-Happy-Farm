using UnityEngine;

public interface ISaveable
{
    string GetUniqueID();
    object CaptureState();
    void RestoreState(object state);
}

public interface IDynamicSpawned
{
    string GetPrefabName();
    void SetUniqueID(string id);
}