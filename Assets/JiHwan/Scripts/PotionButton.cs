using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionButton : ItemButton
{
    [Header("포션")]
    public TextMeshProUGUI madeTime;
    public List<Image> ingredients;
    private List<Sprite> ingredientSprites = new List<Sprite>();
    public List<TextMeshProUGUI> ingredientCounts = new List<TextMeshProUGUI>();
    public Sprite milkIcon;
    public Sprite eggIcon;
    public SlideToggle createToggle;

    private PotionData potionData;

    private void Awake()
    {
        SaveManager.Instance.OnPlayerDataLoaded += HandlePlayerDataLoaded;
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.OnPlayerDataLoaded -= HandlePlayerDataLoaded;
    }

    private void OnEnable()
    {
        if (baseData == null) return;

        EventManager.AddListener<PotionCountChanged>(HandlePotionCountChanged);

        if (PotionUnlockData.CanUnlock(potionData.index))
            Unlock();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<PotionCountChanged>(HandlePotionCountChanged);
    }

    private void Update()
    {
        ToggleSwitch();
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.PotionData)
        {
            potionData = (PotionData)data;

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

            bool unlocked = SaveManager.Instance.nowPlayer.UnlockedPotions[baseData.index];
            isLocked = !unlocked;
            lockImage.SetActive(!unlocked);

            if (SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] && !createToggle.isOn)
                createToggle.Toggle();
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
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

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        EventManager.AddListener<PotionCountChanged>(HandlePotionCountChanged);

        bool unlocked = playerData.UnlockedPotions[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    private void HandlePotionCountChanged(PotionCountChanged e)
    {
        if (!SaveManager.Instance.nowPlayer.UnlockedPotions[baseData.index] && PotionUnlockData.CanUnlock(baseData.index))
        {
            Unlock();
            SaveManager.Instance.nowPlayer.UnlockedPotions[baseData.index] = true;
        }
    }

    //private bool CanUnlock(int potionIndex)
    //{
    //    var cond = PotionUnlockData.Conditions.Find(c => c.potionIndex == potionIndex);
    //    if (cond == null) return false;

    //    var counts = SaveManager.Instance.nowPlayer.CreatePotionCount;
    //    foreach (var req in cond.requirements)
    //    {
    //        if (req.targetPotionIndex >= counts.Count) return false;
    //        if (counts[req.targetPotionIndex] < req.requiredCount) return false;
    //    }
    //    return true;
    //}

    private void Unlock()
    {
        isLocked = false;
        lockImage.SetActive(false);
        SaveManager.Instance.nowPlayer.UnlockedPotions[potionData.index] = true;
    }

    private void ToggleSwitch()
    {
        if (SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] && !createToggle.isOn)
        {
            SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] = false;
            KettleController.Instance.RemovePotion(potionData);
        }

        else if (!SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] && createToggle.isOn)
        {
            SaveManager.Instance.nowPlayer.CreatePotion[potionData.index] = true;
            KettleController.Instance.AddPotion(potionData);
        }
    }
}
