using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreButton : ItemButton
{
    [Header("포션")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;


    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.PotionData)
        {
            PotionData potionData = (PotionData)data;
            //currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[data.index].ToString();
            point.text = data.SellPrice.ToString();
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        if (isLocked)
            lockImage.SetActive(true);

        // if (toolTip == null)
        // {
        //    toolTip = GameObject.Find("ToolTip");
        //    toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        // }
    }
}
