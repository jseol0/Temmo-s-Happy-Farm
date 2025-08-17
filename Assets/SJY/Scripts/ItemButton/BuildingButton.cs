using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingButton : ItemButton
{
    [Header("°Ç¹°")]
    public TextMeshProUGUI buildTime;
    public TextMeshProUGUI cost;

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.BuildingData)
        {
            BuildingData buildingData = (BuildingData)data;
            buildTime.text = ((int)buildingData.BuildTime / 60).ToString() + "M " + ((int)buildingData.BuildTime % 60).ToString() + "S";
            cost.text = buildingData.Cost[0].ToString();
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
