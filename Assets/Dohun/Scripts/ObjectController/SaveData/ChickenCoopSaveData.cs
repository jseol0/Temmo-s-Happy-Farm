using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChickenSaveData
{
    public float SpawnTimer;
    public float GrowTimer;
    public ChickenState State;
    public Vector3 Position;
    public Vector3 Destination;
    public bool IsMoving;
    public float MoveTimer;
}

public class ChickenCoopSaveData
{
    public int currentChickensNum;
    public List<ChickenSaveData> chickenSaveData = new();
}
