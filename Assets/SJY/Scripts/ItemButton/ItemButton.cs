using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("공용")]
    public Image itemImage;
    public GameObject mouseOnImage;
    public GameObject lockImage;
    public TextMeshProUGUI cost;
    public TextMeshProUGUI itemName;
    protected BaseData baseData;

    public GameObject toolTip;

    public bool isLocked = false;

    [Header("마우스 따라다니는 이미지")]
    public bool isFollowing = false;
    [SerializeField]
    private Vector2 followOffset = new Vector2(50, -50);
    public Image followImage;

    void Update()
    {
        if (isFollowing)
        {
            Vector2 mousePos = Input.mousePosition;
            Vector2 newPos = mousePos + followOffset;
            followImage.rectTransform.position = newPos;
        }
    }

    public virtual void SetData(BaseData data)
    {
        baseData = data;

        itemImage.sprite = baseData.Icon;
        cost.text = baseData.Cost.ToString();
        itemName.text = baseData.NameString;

        if (baseData.index == 0)
        {
            isLocked = false;
            lockImage.SetActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mouseOnImage != null && !lockImage.activeSelf)
            mouseOnImage.SetActive(true);

        //if (toolTip != null)
        //{
        //    toolTip.GetComponent<ToolTip>().ShowToolTip();
        //}
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseOnImage != null)
            mouseOnImage.SetActive(false);

        //if (toolTip != null)
        //{
        //    toolTip.GetComponent<ToolTip>().HideToolTip();
        //}
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked == true || lockImage.activeSelf)
        {
            isLocked = false;
            lockImage.SetActive(false);

            return;
        }

        switch (baseData.DataType)
        {
            case DataType.BuildingData:
                var buildingData = baseData as BuildingData;
                BuildManager.Instance.SetPreview(buildingData.type);
                break;
            //case DataType.FruitData:
            //    var fruitData = baseData as FruitData;
            //    BuildManager.Instance.SetPreview(fruitData.type);
            //    break;
            case DataType.CropData:
                if (GameManager.Instance.isCropMode == false)
                {
                    GameManager.Instance.SetCropMode(baseData as CropData);
                    EventManager.AddListener<EndCropModeEvent>(StopFollowing);

                    isFollowing = true;

                    followImage.sprite = baseData.Icon;
                    followImage.gameObject.SetActive(true);
                }
                break;
        }
    }

    public void StopFollowing(EndCropModeEvent _)
    {
        if (followImage == null) return;

        Debug.Log("StopFollowing called");
        isFollowing = false;
        followImage.gameObject.SetActive(false);
        EventManager.RemoveListener<EndCropModeEvent>(StopFollowing);
    }
}
