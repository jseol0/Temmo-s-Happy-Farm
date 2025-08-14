using TMPro;
using UnityEngine;

public class FruitButton : ItemButton
{
    [Header("과일")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI growTime;

    private void Awake()
    {
        // SaveManager에서 PlayerData 로드가 끝났을 때 재구독
        SaveManager.Instance.OnPlayerDataLoaded += HandlePlayerDataLoaded;
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.OnPlayerDataLoaded -= HandlePlayerDataLoaded;
    }

    private void OnEnable()
    {
        if (baseData == null) return;  // baseData가 없으면 처리하지 않음

        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            SaveManager.Instance.nowPlayer.OnFruitCountChanged += HandleFruitCountChanged;
            currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[baseData.index].ToString();
        }
    }

    private void OnDisable()
    {
        if (SaveManager.Instance?.nowPlayer != null)
            SaveManager.Instance.nowPlayer.OnFruitCountChanged -= HandleFruitCountChanged;
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.FruitData)
        {
            FruitData fruitData = (FruitData)data;
            currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[data.index].ToString();
            point.text = data.SellPrice.ToString();
            growTime.text = (fruitData.TimeToGrow / 60f).ToString() + "M " + (fruitData.TimeToGrow % 60f).ToString() + "S";
        }
        else
        {
            Debug.LogError("FruitButton can only handle FruitData.");
        }

        bool unlocked = SaveManager.Instance.nowPlayer.UnlockedFruits[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);

        if (toolTip == null)
        {
            toolTip = GameObject.Find("ToolTip");
            toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        }
    }

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        playerData.OnFruitCountChanged += HandleFruitCountChanged;

        currentCount.text = playerData.FruitCount[baseData.index].ToString();
        bool unlocked = playerData.UnlockedFruits[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    private void HandleFruitCountChanged(int index)
    {
        if (baseData.index == index)
        {
            currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[baseData.index].ToString();
        }

        if (!SaveManager.Instance.nowPlayer.UnlockedFruits[baseData.index] && CanUnlock(baseData.index))
        {
            Unlock();
            SaveManager.Instance.nowPlayer.UnlockedFruits[baseData.index] = true;
        }
    }

    private bool CanUnlock(int fruitIndex)
    {
        var cond = FruitUnlockData.Conditions.Find(c => c.fruitIndex == fruitIndex);
        if (cond == null) return false;

        var counts = SaveManager.Instance.nowPlayer.FruitCount;
        foreach (var req in cond.requirements)
        {
            if (req.targetFruitIndex >= counts.Count) return false;
            if (counts[req.targetFruitIndex] < req.requiredCount) return false;
        }
        return true;
    }

    private void Unlock()
    {
        isLocked = false;
        lockImage.SetActive(false);
    }
}
