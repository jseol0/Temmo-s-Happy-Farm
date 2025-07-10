using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Image itemImage;
    public GameObject mouseOnImage;
    public GameObject LockImage;

    public bool isSelected = false;
    public bool isLocked = false;

    public void SetData(ItemData data)
    {
        itemImage.sprite = data.icon;
        if (isLocked)
            LockImage.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mouseOnImage != null || !LockImage.activeSelf)
            mouseOnImage.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseOnImage != null)
            mouseOnImage.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked == false || LockImage.activeSelf)
        {
            LockImage.SetActive(true);
        }
    }
}
