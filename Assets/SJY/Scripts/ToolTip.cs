using TMPro;
using UnityEngine;

public class ToolTip : MonoBehaviour
{
    public TextMeshProUGUI Name;
    public TextMeshProUGUI Cost;
    public TextMeshProUGUI SellPrice;

    void Start()
    {
        HideToolTip();
    }

    public void UpdateToolTip(ItemData itemData)
    {
        Name.text = itemData.NameString;
        Cost.text = "Cost : " + itemData.Cost.ToString();
        SellPrice.text = "Sell Price : " + itemData.SellPrice.ToString();
    }

    public void ShowToolTip()
    {
        gameObject.GetComponent<CanvasGroup>().alpha = 1;
        gameObject.GetComponent<CanvasGroup>().blocksRaycasts = true;
    }

    public void HideToolTip()
    {
        gameObject.GetComponent<CanvasGroup>().alpha = 0;
        gameObject.GetComponent<CanvasGroup>().blocksRaycasts = false;
    }
}
