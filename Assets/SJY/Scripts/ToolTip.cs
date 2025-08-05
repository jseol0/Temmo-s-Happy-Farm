using TMPro;
using UnityEngine;

/*Todo
    텍스트에 맞는 아이콘 찾기 SellPrice - 동전,  Grow Time - 시계
    BaseData에서 datatype을 받아와서 형변환 후 정보 받기
    
*/

public class ToolTip : MonoBehaviour
{
    public TextMeshProUGUI Name;
    public TextMeshProUGUI SellPrice;
    public TextMeshProUGUI GrowTime;
    //CropData crop;
    //BuildingData building;

    void Start()
    {
        HideToolTip();
    }

    public void UpdateToolTip(BaseData itemData)
    {
        //BaseData에서 datatype을 받아와서 형변환 후 정보 받기
        //crop = itemData as CropData;
        //if (crop != null)
        //{
        //    GrowTime.text = "Grow Time : " + crop.TimeToGrow.ToString();
        //}

        //building = itemData as BuildingData;
        //if (building != null)
        //{
        //    GrowTime.text = "Build Time : " + building.BuildTime.ToString();
        //}

        Name.text = itemData.NameString;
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
