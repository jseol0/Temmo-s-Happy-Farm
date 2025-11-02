using System.Collections.Generic;
using UnityEngine;

public enum CostType { Gold, Crop, Tree }
[CreateAssetMenu(menuName = "Data/IncrementalPriceData")]
public class IncrementalPriceData : ScriptableObject
{
    [SerializeField] private float GoldMultiplier = 1.5f;
    [SerializeField] private float CropMultiplier = 1.5f;
    [SerializeField] private float TreeMultiplier = 1.5f;
    [SerializeField] private List<int> GoldPrice;
    [SerializeField] private List<int> CropPrice;
    [SerializeField] private List<int> TreePrice;
    private Dictionary<CostType, List<int>> costDic;
    public IReadOnlyDictionary<CostType, List<int>> CostDic => costDic ?? BuildDictionary();

    public Dictionary<CostType, List<int>> BuildDictionary()
    {
        GoldPrice ??= new();
        CropPrice ??= new();
        TreePrice ??= new();

        return costDic = new Dictionary<CostType, List<int>>
        {
            [CostType.Gold] = GoldPrice,
            [CostType.Crop] = CropPrice,
            [CostType.Tree] = TreePrice,
        };
    }

    public (int Gold, int Crop, int Tree) GetCost(int index)
    {
        int gold, crop, tree;
        gold = GetCost(CostType.Gold, index);
        crop = GetCost(CostType.Crop, index);
        tree = GetCost(CostType.Tree, index);

        return (gold, crop, tree);
    }

    private int GetCost(CostType type, int index)
    {
        if (!CostDic.TryGetValue(type, out var list) || list == null || list.Count == 0)
            return 0;

        float priceMultiplier = type switch
        {
            CostType.Gold => GoldMultiplier,
            CostType.Crop => CropMultiplier,
            CostType.Tree => TreeMultiplier,
            _ => 1f
        };

        if (index < 0) index = 0;
        // 가격 리스트에 없는부분은 multiplier만큼 곱해서 가격 반환
        if (index >= list.Count)
        {
            float multiplier = Mathf.Pow(priceMultiplier, index - (list.Count - 1));
            //1의자릿수 반올림
            int result = Mathf.RoundToInt(list[^1] * multiplier);
            return result;
        }

        return list[index];
    }
}
