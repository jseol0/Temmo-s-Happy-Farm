using UnityEngine;

public enum CropType
{
    carrot,
    corn,
}
[CreateAssetMenu(menuName = "Building/CropData")]
public class CropData : ScriptableObject
{
    public int index;
    public CropType type;
    public string Name;
    public string Tooltip;
    public float Cost;
    public float SellPrice;
    public int MaxGrowthStage;
    public Sprite[] sprites; // 각 성장 단계에서 스프라이트

    private void OnValidate()
    {
        if (MaxGrowthStage < 0)
            Debug.LogWarning($"{Name} 작물의 최대 성장 단계가 음수입니다");
        if (sprites != null && MaxGrowthStage < sprites.Length)
        {
            Debug.LogWarning($"{Name} 작물의 최대 성장 단계보다 스프라이트의 수가 많습니다");
            return; 
        }

        if (sprites == null || sprites.Length != MaxGrowthStage)
        {
            Sprite[] newSprite = new Sprite[MaxGrowthStage];
            for(int i = 0; i < (sprites?.Length ?? 0) ; i++)
            {
                newSprite[i] = sprites[i];
            }
#if UNITY_EDITOR
            UnityEditor.Undo.RecordObject(this, "Resize Sprite Array");
            UnityEditor.EditorUtility.SetDirty(this);
#endif
            sprites = newSprite;
        }

        string missingIndex = "";
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] == null)
                missingIndex += $" {i}";
        }
        if (missingIndex != "")
            Debug.LogWarning($"{Name} 작물의 {missingIndex} 스프라이트가 비어있습니다");
    }
}
