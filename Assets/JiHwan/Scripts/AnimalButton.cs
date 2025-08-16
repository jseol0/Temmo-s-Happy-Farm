using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnimalButton : ItemButton
{
    [Header("동물")]
    public TextMeshProUGUI currentCount;
    public Image AnimalItemImage;


    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.AnimalData)
        {
            AnimalData animalData = (AnimalData)data;
            //currentCount.text = SaveManager.Instance.nowPlayer.AnimalItemCount[data.index].ToString();
            AnimalItemImage.sprite = animalData.DroppedItemData.Icon;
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
