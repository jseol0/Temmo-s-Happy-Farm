using System;
using System.Collections.Generic;

[Serializable]
public class SaveFileData
{
    public PlayerData playerData = new();
    public KettleSaveData kettleData = new();
    public List<DynamicObjectSaveData> dynamicObjects = new();

    public List<int> unlockedRegionIds = new List<int>();
}
