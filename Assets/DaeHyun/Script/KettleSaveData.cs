using System.Collections.Generic;

[System.Serializable]
public class KettleSaveData
{
    public bool IsMaking;
    public float CurrentTime;
    public float TargetTime;
    public int PotionIndex;
    public PotionData PotionData;

    public List<PotionData> ActivePotions = new List<PotionData>();
}