using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionButton : ItemButton
{
    [Header("포션")]
    //public TextMeshProUGUI currentCount;
    //public TextMeshProUGUI point;
    public TextMeshProUGUI madeTime;
    public List<Image> ingredients;
    private List<Sprite> ingredientSprites = new List<Sprite>();
    public List<TextMeshProUGUI> ingredientCounts = new List<TextMeshProUGUI>();
    public Sprite milkIcon;
    public Sprite eggIcon;

    private List<Sprite> CropNamesToSprites(List<string> cropNames)
    {
        List<Sprite> sprites = new List<Sprite>();
        Sprite[] resources = Resources.LoadAll<Sprite>("Crops/farming-Plants-items");
        foreach (string cropName in cropNames)
        {
            if (cropName == "Milk")
            {
                sprites.Add(milkIcon);
                continue;
            }
            else if (cropName == "Egg")
            {
                sprites.Add(eggIcon);
                continue;
            }
            Sprite sprite = System.Array.Find(resources, s => s.name == cropName);
            Debug.Log(sprite.name);
            if (sprite != null)
            {
                sprites.Add(sprite);
            }
            else
            {
                Debug.LogWarning("Crop sprite not found: " + cropName);
            }
        }
        return sprites;
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.PotionData)
        {
            PotionData potionData = (PotionData)data;
            //currentCount.text = potionData.CurrentCount.ToString();
            //point.text = data.SellPrice.ToString();
            madeTime.text = potionData.TimeToMakeForSeconds.ToString();
            ingredientSprites = CropNamesToSprites(potionData.CropNames);

            for (int i = 0; i < ingredients.Count; i++) // Set up ingredients
            {
                if (i < potionData.CropNames.Count)
                {
                    ingredients[i].sprite = ingredientSprites[i];
                    ingredientCounts[i].text = potionData.UseCropCounts[i].ToString();
                    ingredients[i].gameObject.SetActive(true);
                }
                else
                {
                    ingredients[i].gameObject.SetActive(false);
                }
            }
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
