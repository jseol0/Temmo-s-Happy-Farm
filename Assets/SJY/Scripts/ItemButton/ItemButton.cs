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

    /*
      currentCount : 건물 빼고 모두   if)가마솥이 건물이면 가마솥은 갯수가 있어야함
      point : 작물 : 새싹포인트, 과일 : 나무포인트, 포션 : 돈
      watering : 작물, 과일
      growTime : 작물, 과일, 건물, 포션
      ingredient : 포션

      포션 : 포션 재료 itemdata를 가지고 있어야함
      
    */
    //[Header("작물, 과일, 가축, 건축, 포션, 가마솥")]
    //public TextMeshProUGUI currentCount;
    //public TextMeshProUGUI point;
    //public TextMeshProUGUI watering;
    //public TextMeshProUGUI growTime;
    //public List<Image> ingredient;

    public GameObject toolTip;

    public bool isSelected = false;
    public bool isLocked = false;

    protected BaseData baseData;

    public virtual void SetData(BaseData data)
    {
        baseData = data;

        itemImage.sprite = baseData.Icon;
        cost.text = baseData.Cost.ToString();
        itemName.text = baseData.NameString;

        //if (baseData.DataType == DataType.CropData)
        //    SetCropData(baseData);
        //else if (baseData.DataType == DataType.FruitData)
        //    SetFruitData(baseData);
        //else if (baseData.DataType == DataType.BuildingData)
        //    SetBuildingData(baseData);
        ////else if (data.DataType == DataType.PotionData)
        ////    SetPotionData(data);

        //if (isLocked)
        //    lockImage.SetActive(true);

        ////생성순서 때문에 멤버변수로 선언하지 않고 GameObject.Find로 찾는 방식으로 구현
        //if (toolTip == null)
        //{
        //    toolTip = GameObject.Find("ToolTip");
        //    toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        //}
    }

    //private void SetCropData(BaseData data)
    //{

    //    CropData cropData = data as CropData;
    //    point.text = data.SellPrice.ToString();
    //    growTime.text = cropData.TimeToGrow.ToString();

    //    //currentCount.text = data.currentCount.ToString(현재 개수);
    //    watering.text = cropData.WateringCount.ToString();
    //}

    //private void SetFruitData(BaseData data)
    //{
    //    FruitData fruitData = data as FruitData;
    //    point.text = data.SellPrice.ToString();
    //    growTime.text = fruitData.TimeToGrow.ToString();

    //    //currentCount.text = data.currentCount.ToString(현재 개수);
    //}

    //private void SetBuildingData(BaseData data)
    //{
    //    BuildingData buildingData = data as BuildingData;
    //    growTime.text = buildingData.BuildTime.ToString();
    //}

    //private void SetPotionData(BaseData data)
    //{
    //    //PotionData potionData = data as PotionData;
    //    //growTime.text = potionData.BuildTime.ToString();
    //}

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
        //if (isLocked == true || lockImage.activeSelf)
        //{
        //    isLocked = false;
        //    lockImage.SetActive(false);
        //}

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
        }
    }
}
