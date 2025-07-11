using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Image itemImage;
    public GameObject mouseOnImage;
    public GameObject lockImage;
    public GameObject toolTip;

    public bool isSelected = false;
    public bool isLocked = false;

    public void SetData(ItemDataParent data)
    {
        itemImage.sprite = data.Icon;
        if (isLocked)
            lockImage.SetActive(true);

        if (toolTip == null)
        {
            toolTip = GameObject.Find("ToolTip");
            toolTip.GetComponent<ToolTip>().UpdateToolTip(data);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mouseOnImage != null || !lockImage.activeSelf)
            mouseOnImage.SetActive(true);

        if (toolTip != null)
        {
            toolTip.GetComponent<CanvasGroup>().alpha = 1;
            toolTip.GetComponent<CanvasGroup>().blocksRaycasts = true;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseOnImage != null)
            mouseOnImage.SetActive(false);

        if (toolTip != null)
        {
            toolTip.GetComponent<CanvasGroup>().alpha = 0;
            toolTip.GetComponent<CanvasGroup>().blocksRaycasts = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked == true || lockImage.activeSelf)
        {
            lockImage.SetActive(false);
        }
    }
}
