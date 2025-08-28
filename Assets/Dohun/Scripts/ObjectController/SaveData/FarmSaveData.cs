using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 농장 건물의 저장을 위한 데이터 클래스
/// </summary>
public class FarmSaveData
{
    public CropData CurrentCropData;
    public CropData NextCropData;
    public FarmState State;
    public bool IsTileWet;
    public float GrowTimer;
    public float WetTimer; 
    public List<bool> IsPlantedList;
    public List<bool> IsWateredList;
    public List<bool> IsHarvestedList;
    public List<bool> IsWatingList;
    public CommonBuildingSaveData commonData;
}
