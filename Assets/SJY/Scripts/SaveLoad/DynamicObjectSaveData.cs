using System;
using UnityEngine;

[Serializable]
public class DynamicObjectSaveData
{
    public string uniqueID;
    public string prefabName;
    public Vector3 position;
    //public Quaternion rotation;
    public string stateJson;
}
