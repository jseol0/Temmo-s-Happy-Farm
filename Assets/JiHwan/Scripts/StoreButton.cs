using TMPro;
using UnityEngine;

public class StoreButton : ItemButton
{
    [Header("포션")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public SlideToggle saleToggle;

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

        currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[baseData.index].ToString();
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
            currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[data.index].ToString();
            point.text = potionData.PriceGold.ToString();
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        bool unlocked = SaveManager.Instance.nowPlayer.UnlockedPotions[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);

        if (SaveManager.Instance.nowPlayer.SalePotion[potionData.index] && !saleToggle.isOn)
            saleToggle.Toggle();
    }

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        EventManager.AddListener<PotionCountChanged>(HandlePotionCountChanged);

        currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[baseData.index].ToString();
        bool unlocked = playerData.UnlockedPotions[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    private void HandlePotionCountChanged(PotionCountChanged e)
    {
        if (e.index == baseData.index)
        {
            currentCount.text = e.newCount.ToString();
        }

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
        if (SaveManager.Instance.nowPlayer.SalePotion[potionData.index] && !saleToggle.isOn)
            SaveManager.Instance.nowPlayer.SalePotion[potionData.index] = false;
        else if (!SaveManager.Instance.nowPlayer.SalePotion[potionData.index] && saleToggle.isOn)
            SaveManager.Instance.nowPlayer.SalePotion[potionData.index] = true;
    }
}
