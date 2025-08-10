using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionButton : ItemButton
{
    [Header("Æ÷¼Ç")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI watering;
    public TextMeshProUGUI growTime;
    public List<Image> ingredient;

    public override void SetData(BaseData data)
    {
        //base.SetData(data);
        //if (data.DataType == DataType.PotionData)
        //{
        //    PotionData potionData = (PotionData)data;
        //    //currentCount.text = potionData.CurrentCount.ToString();
        //    point.text = data.SellPrice.ToString();
        //    growTime.text = potionData.TimeToGrow.ToString();

        //    for (int i = 0; i < ingredient.Count; i++)
        //    {
        //        if (i < potionData.Ingredients.Count)
        //        {
        //            ingredient[i].sprite = potionData.Ingredients[i];
        //            ingredient[i].gameObject.SetActive(true);
        //        }
        //        else
        //        {
        //            ingredient[i].gameObject.SetActive(false);
        //        }
        //    }
        //}
        //else
        //{
        //    Debug.LogError("PotionButton can only handle PotionData.");
        //}

        //if (isLocked)
        //    lockImage.SetActive(true);

        //if (toolTip == null)
        //{
        //    toolTip = GameObject.Find("ToolTip");
        //    toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        //}
    }
}
