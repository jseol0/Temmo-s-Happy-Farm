using TMPro;
using UnityEngine;

public class ToolTip : MonoBehaviour
{
    public TextMeshProUGUI Name;
    public TextMeshProUGUI Cost;
    public TextMeshProUGUI SellPrice;

    void Start()
    {
        gameObject.GetComponent<CanvasGroup>().alpha = 0;
        gameObject.GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void UpdateToolTip(ItemDataParent itemData)
    {
        Name.text = itemData.Name;
        Cost.text = "Cost : " + itemData.Cost.ToString();
        SellPrice.text = "Sell Price : " + itemData.SellPrice.ToString();
    }
}
