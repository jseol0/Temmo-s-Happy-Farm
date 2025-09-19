using TMPro;
using UnityEngine;

public class ToolTip : MonoBehaviour
{
    public TextMeshProUGUI DescriptionString;

    void Start()
    {
        HideToolTip();
    }

    public void UpdateToolTip(BaseData itemData)
    {
        //DescriptionString.text = itemData.DescriptionString;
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
