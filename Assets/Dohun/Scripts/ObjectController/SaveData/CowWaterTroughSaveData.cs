using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CowSaveData
{
    public float SpawnTimer;
    public float GrowTimer;
    public CowState State;
    public bool IsGoingToWater;
    public bool IsMoving;
    public Vector2 Destination;
    public float MoveTimer;
    public bool FlipX;
    public bool IsWatered;
}

public class CowWaterTroughSaveData
{
    public List<CowSaveData> CowSaveDataList;
    public int RemainingWater;
    public CommonBuildingSaveData CommonData;
}
