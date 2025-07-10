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
    public Sprite[] Sprites; // 각 성장 단계에서 스프라이트
    public Sprite Icon;

    private void OnValidate()
    {
        if (MaxGrowthStage < 0)
            Debug.LogWarning($"{Name} 작물의 최대 성장 단계가 음수입니다");
        if (Sprites != null && MaxGrowthStage < Sprites.Length)
        {
            Debug.LogWarning($"{Name} 작물의 최대 성장 단계보다 스프라이트의 수가 많습니다");
            return; 
        }

        if (Sprites == null || Sprites.Length != MaxGrowthStage)
        {
            Sprite[] newSprite = new Sprite[MaxGrowthStage];
            for(int i = 0; i < (Sprites?.Length ?? 0) ; i++)
            {
                newSprite[i] = Sprites[i];
            }
#if UNITY_EDITOR
            UnityEditor.Undo.RecordObject(this, "Resize Sprite Array");
            UnityEditor.EditorUtility.SetDirty(this);
#endif
            Sprites = newSprite;
        }

        string missingIndex = "";
        for (int i = 0; i < Sprites.Length; i++)
        {
            if (Sprites[i] == null)
                missingIndex += $" {i}";
        }
        if (missingIndex != "")
            Debug.LogWarning($"{Name} 작물의 {missingIndex} 스프라이트가 비어있습니다");
    }
}
