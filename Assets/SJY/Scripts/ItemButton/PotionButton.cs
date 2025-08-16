using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionButton : ItemButton
{
    [Header("포션")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI growTime;
    public List<Image> ingredient;
    public Toggle createToggle;

    private void Awake()
    {
        SaveManager.Instance.OnPlayerDataLoaded += HandlePlayerDataLoaded;
    }

    private void Update()
    {
        if (createToggle.isOn)
        {
            // 재료 체크

            //kettleController.StartMakePotion()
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
            SaveManager.Instance.nowPlayer.OnPotionCountChanged += HandleCropCountChanged;
            currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[baseData.index].ToString();
        }
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.PotionData)
        {
            PotionData potionData = (PotionData)data;
            //currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[data.index].ToString(); ;
            point.text = potionData.PriceGold.ToString();
            growTime.text = ((int)potionData.TimeToMakeForSeconds / 60).ToString() + "M " + ((int)potionData.TimeToMakeForSeconds % 60).ToString() + "S";

            //for (int i = 0; i < ingredient.Count; i++)
            //{
            //    if (i < potionData.Ingredients.Count)
            //    {
            //        ingredient[i].sprite = potionData.Ingredients[i];
            //        ingredient[i].gameObject.SetActive(true);
            //    }
            //    else
            //    {
            //        ingredient[i].gameObject.SetActive(false);
            //    }
            //}

            SetIngredient(potionData);
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        //if (isLocked)
        //    lockImage.SetActive(true);

        //if (toolTip == null)
        //{
        //    toolTip = GameObject.Find("ToolTip");
        //    toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        //}
    }

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        playerData.OnPotionCountChanged += HandleCropCountChanged;

        currentCount.text = playerData.PotionCount[baseData.index].ToString();
    }

    private void HandleCropCountChanged(int index)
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
                    ingredient[i].sprite = potionData.RequiredCrops[i].Icon;
                else
                {
                    ingredient[i].gameObject.SetActive(false);
                }
            }
        }

    }
}