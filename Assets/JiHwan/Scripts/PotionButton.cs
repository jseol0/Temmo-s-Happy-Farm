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
    public SlideToggle createToggle;

    private PotionData potionData;

    private void Update()
    {
        ToggleSwitch();

        if (createToggle.isOn)
        {
            if (potionData == null)
                return;

            if (CanCraft(potionData))
            {
                SpendPotionRequiredItems();
                KettleController.Instance.StartMakePotion(potionData);
            }
            else
            {
                Debug.LogWarning("포션 제작에 필요한 재료가 부족합니다.");
            }
        }
    }

    private List<Sprite> CropNamesToSprites(List<string> cropNames)
    {
        List<Sprite> sprites = new List<Sprite>();
        Sprite[] resources1 = Resources.LoadAll<Sprite>("Crops/farming-Plants-items");
        Sprite[] resources2 = Resources.LoadAll<Sprite>("Crops/4Fruit");

        List<Sprite> allResources = new List<Sprite>();
        allResources.AddRange(resources1);
        allResources.AddRange(resources2);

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
            //Sprite sprite = System.Array.Find(resources, s => s.name == cropName);
            Sprite sprite = allResources.Find(s => s.name == cropName);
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
            potionData = (PotionData)data;
            //currentCount.text = potionData.CurrentCount.ToString();
            //point.text = data.SellPrice.ToString();
            madeTime.text = ((int)potionData.TimeToMakeForSeconds / 60).ToString() + "M " +
                ((int)potionData.TimeToMakeForSeconds % 60).ToString() + "S";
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

            if (SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] && !createToggle.isOn)
                createToggle.Toggle();
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }
    }

    private bool CanCraft(PotionData potionData)
    {
        for (int i = 0; i < potionData.RequiredCrops.Count; i++)
        {
            if (potionData.RequiredCrops[i].DataType == DataType.CropData)
            {
                if (SaveManager.Instance.nowPlayer.CropCount[potionData.RequiredCrops[i].index] < potionData.UseCropCounts[i])
                    return false;
            }
            else if (potionData.RequiredCrops[i].DataType == DataType.FruitData)
            {
                if (SaveManager.Instance.nowPlayer.FruitCount[potionData.RequiredCrops[i].index] < potionData.UseCropCounts[i])
                    return false;
            }
            else if (potionData.RequiredCrops[i].DataType == DataType.AnimalItemData)
            {
                if (SaveManager.Instance.nowPlayer.AnimalItemCount[potionData.RequiredCrops[i].index] < potionData.UseCropCounts[i])
                    return false;
            }
        }

        return true;
    }

    private void SpendPotionRequiredItems()
    {
        for (int i = 0; i < potionData.RequiredCrops.Count; i++)
        {
            if (potionData.RequiredCrops[i].DataType == DataType.CropData)
            {
                SaveManager.Instance.nowPlayer.SpendCrop(potionData.RequiredCrops[i].index, potionData.UseCropCounts[i]);
            }
            else if (potionData.RequiredCrops[i].DataType == DataType.FruitData)
            {
                SaveManager.Instance.nowPlayer.SpendFruit(potionData.RequiredCrops[i].index, potionData.UseCropCounts[i]);
            }
            else if (potionData.RequiredCrops[i].DataType == DataType.AnimalItemData)
            {
                SaveManager.Instance.nowPlayer.SpendAnimalItem(potionData.RequiredCrops[i].index, potionData.UseCropCounts[i]);
            }
        }
    }

    private void ToggleSwitch()
    {
        if (SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] && !createToggle.isOn)
            SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] = false;
        else if (!SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] && createToggle.isOn)
            SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] = true;
    }
}
