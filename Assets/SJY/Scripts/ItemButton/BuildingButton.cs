using TMPro;
using UnityEngine;

public class BuildingButton : ItemButton
{
    [Header("°Ç¹°")]
    public TextMeshProUGUI buildTime;

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.BuildingData)
        {
            BuildingData buildingData = (BuildingData)data;
            //currentCount.text = buildingData.CurrentCount.ToString();
            buildTime.text = buildingData.BuildTime.ToString();
        }
        else
        {
            Debug.LogError("BuildingButton can only handle BuildingData.");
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
