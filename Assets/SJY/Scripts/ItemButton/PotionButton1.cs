using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionButton1 : ItemButton
{
    [Header("포션")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI growTime;
    public List<Image> ingredient;
    public List<TextMeshProUGUI> ingredientCount;
    public Toggle createToggle;

    private PotionData potionData;

    private void Awake()
    {
        SaveManager.Instance.OnPlayerDataLoaded += HandlePlayerDataLoaded;
    }

    private void Update()
    {
        if (createToggle.isOn)
        {
            if (potionData == null)
                return;

            if (CanCraft(potionData))
            {
                KettleController.Instance.StartMakePotion(potionData);
            }
            else
            {
                Debug.LogWarning("포션 제작에 필요한 재료가 부족합니다.");
            }
        }
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.OnPlayerDataLoaded -= HandlePlayerDataLoaded;
    }

    private void OnEnable()
    {
        if (baseData == null) return;

        // 현재 PlayerData에 구독 + 최신 값 동기화
        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            //SaveManager.Instance.nowPlayer.OnPotionCountChanged += HandlePotionCountChanged;
            currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[baseData.index].ToString();
        }
    }

    private void OnDisable()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            //SaveManager.Instance.nowPlayer.OnPotionCountChanged -= HandlePotionCountChanged;
        }
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.PotionData)
        {
            potionData = (PotionData)data;
            currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[data.index].ToString();
            point.text = potionData.PriceGold.ToString();
            growTime.text = ((int)potionData.TimeToMakeForSeconds / 60).ToString() + "M " + ((int)potionData.TimeToMakeForSeconds % 60).ToString() + "S";

            SetIngredient(potionData);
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

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        //playerData.OnPotionCountChanged += HandlePotionCountChanged;

        currentCount.text = playerData.PotionCount[baseData.index].ToString();
    }

    private void HandlePotionCountChanged(int index)
    {
        if (baseData.index == index)
        {
            currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[baseData.index].ToString();
        }
    }

    private void SetIngredient(PotionData potionData)
    {
        if (potionData.RequiredCrops != null && potionData.RequiredCrops.Count > 0)
        {
            for (int i = 0; i < ingredient.Count; i++)
            {
                if (i < potionData.RequiredCrops.Count)
                {
                    ingredient[i].sprite = potionData.RequiredCrops[i].Icon;
                    if (potionData.UseCropCounts[i] != 1)
                        ingredientCount[i].text = "x" + potionData.UseCropCounts[i].ToString();
                }
                else
                {
                    ingredient[i].gameObject.SetActive(false);
                }
            }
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
}