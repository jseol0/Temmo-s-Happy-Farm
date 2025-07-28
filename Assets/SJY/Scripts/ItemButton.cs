using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//작물, 동물, 건물에 따른 아이템버튼 요소를 다르게 설정하쟈
//작물, 동물 - cost, currentCount
//건물 - cost만

public class ItemButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Image itemImage;
    public GameObject mouseOnImage;
    public GameObject lockImage;
    public TextMeshProUGUI cost;
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI point;
    public TextMeshProUGUI watering;
    public TextMeshProUGUI growTime;

    public GameObject toolTip;

    public bool isSelected = false;
    public bool isLocked = false;

    public void SetData(BaseData data)
    {
        itemImage.sprite = data.Icon;
        cost.text = data.Cost.ToString();
        if (isLocked)
            lockImage.SetActive(true);

        //생성순서 때문에 멤버변수로 선언하지 않고 GameObject.Find로 찾는 방식으로 구현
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
            toolTip.GetComponent<ToolTip>().ShowToolTip();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseOnImage != null)
            mouseOnImage.SetActive(false);

        if (toolTip != null)
        {
            toolTip.GetComponent<ToolTip>().HideToolTip();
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
