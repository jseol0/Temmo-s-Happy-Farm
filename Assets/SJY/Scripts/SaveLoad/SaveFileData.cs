using System;
using System.Collections.Generic;

[Serializable]
public class SaveFileData
{
    public PlayerData playerData = new();
    public List<DynamicObjectSaveData> dynamicObjects = new();
}
