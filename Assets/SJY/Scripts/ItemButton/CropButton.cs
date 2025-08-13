using TMPro;
using UnityEngine;

public class CropButton : ItemButton
{
    [Header("작물")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI watering;
    public TextMeshProUGUI growTime;

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.CropData)
        {
            CropData cropData = (CropData)data;
            //currentCount.text = cropData.CurrentCount.ToString();
            point.text = data.SellPrice.ToString();
            watering.text = cropData.WateringCount.ToString();
            growTime.text = cropData.TimeToGrow.ToString();

            Debug.Log(point.text + ", " + watering.text + ", " + growTime.text);
        }
        else
        {
            Debug.LogError("CropButton can only handle CropData.");
        }

        if (isLocked)
            lockImage.SetActive(true);

        if (toolTip == null)
        {
            toolTip = GameObject.Find("ToolTip");
            toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        }
    }
}
