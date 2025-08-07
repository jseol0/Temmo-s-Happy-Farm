using TMPro;
using UnityEngine;

public class FruitButton : ItemButton
{
    [Header("°úÀÏ")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI growTime;

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.FruitData)
        {
            FruitData fruitData = (FruitData)data;
            //currentCount.text = fruitData.CurrentCount.ToString();
            point.text = data.SellPrice.ToString();
            growTime.text = fruitData.TimeToGrow.ToString();
        }
        else
        {
            Debug.LogError("FruitButton can only handle FruitData.");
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
