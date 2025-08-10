using UnityEngine;

public enum CropType
{
    carrot,
    corn,
    cabbage,
    tomato,
    eggplant,
    aquaplum,
    napacabbage,
    rice,
    pumpkin,
    radish,
    lumirose,
    purpling,
    Nebula,
    cucumber,
    nothing
}

[CreateAssetMenu(menuName = "Data/CropData")]
public class CropData : ItemData, IDataWithKey<CropType>
{
    [Header("작물 데이터")]
    public CropType type;
    public Sprite SeedIcon;
    public int MaxGrowthStage;
    public float TimeToGrow;
    public int WateringCount;
    public Sprite[] Sprites; // 각 성장 단계에서 스프라이트

    public CropType GetKey()
    {
        return type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (DataType != DataType.CropData)
        {
            DataType = DataType.CropData;
            UnityEditor.EditorUtility.SetDirty(this);
        }

        if (MaxGrowthStage < 0)
            Debug.LogWarning($"{NameString} 작물의 최대 성장 단계가 음수입니다");
        if (Sprites != null && MaxGrowthStage < Sprites.Length)
        {
            Debug.LogWarning($"{NameString} 작물의 최대 성장 단계보다 스프라이트의 수가 많습니다");
            return;
        }

        if (Sprites == null || Sprites.Length != MaxGrowthStage)
        {
            Sprite[] newSprite = new Sprite[MaxGrowthStage];
            for (int i = 0; i < (Sprites?.Length ?? 0); i++)
            {
                newSprite[i] = Sprites[i];
            }
            UnityEditor.Undo.RecordObject(this, "Resize Sprite Array");
            UnityEditor.EditorUtility.SetDirty(this);

            Sprites = newSprite;
        }

        string missingIndex = "";
        for (int i = 0; i < Sprites.Length; i++)
        {
            if (Sprites[i] == null)
                missingIndex += $" {i}";
        }
        if (missingIndex != "")
            Debug.LogWarning($"{NameString} 작물의 {missingIndex} 스프라이트가 비어있습니다");
    }
#endif
}
