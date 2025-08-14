using TMPro;
using UnityEngine;

public class BuildingButton : ItemButton
{
    [Header("°Ç¹°")]
    public TextMeshProUGUI buildTimeM;
    public TextMeshProUGUI buildTimeS;

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.BuildingData)
        {
            BuildingData buildingData = (BuildingData)data;
            //currentCount.text = buildingData.CurrentCount.ToString();
            buildTimeM.text = (buildingData.BuildTime / 60f).ToString();
            buildTimeM.text = (buildingData.BuildTime % 60f).ToString();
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
