using System;
using System.Collections.Generic;
using System.Security;
using UnityEngine;

public enum PotionType
{
    BlackSmallVial,
    BlueSmallVial,
    GoldSmallVial,
    GreenSmallVial,
    LimeSmallVial,
    OrangeSmallVial,
    PinkSmallVial,
    PurpleSmallVial,
    RedSmallVial,
    TurquoiseSmallVial,
    YellowSmallVial,
    BlackBigVial,
    BlueBigVial,
    GoldBigVial,
    GreenBigVial,
    LimeBigVial,
    OrangeBigVial,
    PinkBigVial,
    PurpleBigVial,
    RedBigVial,
    TurquoiseBigVial,
    YellowBigVial,

}

[Serializable]
[CreateAssetMenu(menuName = "Data/PotionData")]
public class PotionData : ItemData, IDataWithKey<PotionType>
{
    [Header("포션 데이터")]
    public PotionType type;
    public float TimeToMakeForSeconds;
    public int PriceGold;
    public List<string> CropNames;
    public List<int> UseCropCounts;

    // CropData를 직접 참조하는 필드 추가
    public List<BaseData> RequiredCrops;



    public PotionType GetKey()
    {
        return type;
    }
#if UNITY_EDITOR
    private void OnValidate()
    {
        if (DataType != DataType.PotionData)
        {
            DataType = DataType.PotionData;
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif
}
