using TMPro;
using UnityEngine;

public class CropButton : ItemButton
{
    [Header("작물")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI watering;
    public TextMeshProUGUI growTime;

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

        EventManager.AddListener<CropCountChanged>(HandleCropCountChanged);
        currentCount.text = SaveManager.Instance.nowPlayer.CropCount[baseData.index].ToString();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<CropCountChanged>(HandleCropCountChanged);
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.CropData)
        {
            CropData cropData = (CropData)data;
            currentCount.text = SaveManager.Instance.nowPlayer.CropCount[data.index].ToString();
            point.text = data.SellPrice.ToString();
            watering.text = cropData.WateringCount.ToString();
            growTime.text = ((int)cropData.TimeToGrow / 60).ToString() + "M " + ((int)cropData.TimeToGrow % 60).ToString() + "S";
        }
        else
        {
            Debug.LogError("CropButton can only handle CropData.");
        }

        //최초 활성화시 해금 체크
        bool unlocked = SaveManager.Instance.nowPlayer.UnlockedCrops[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);

        //툴팁은 없습니다...
        if (toolTip == null)
        {
            toolTip = GameObject.Find("ToolTip");
            toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        }

        EventManager.AddListener<CropCountChanged>(HandleCropCountChanged);
    }

    // PlayerData가 로드되면 호출됨
    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        EventManager.AddListener<CropCountChanged>(HandleCropCountChanged);

        // 최신 값 갱신
        currentCount.text = playerData.CropCount[baseData.index].ToString();

        bool unlocked = playerData.UnlockedCrops[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    private void HandleCropCountChanged(CropCountChanged e)
    {
        if (e.index == baseData.index)
        {
            currentCount.text = e.newCount.ToString();
        }

        if (!SaveManager.Instance.nowPlayer.UnlockedCrops[baseData.index] && CanUnlock(baseData.index))
        {
            Unlock();
            SaveManager.Instance.nowPlayer.UnlockedCrops[baseData.index] = true;
        }
    }

    //해금 체크
    private bool CanUnlock(int cropIndex)
    {
        var cond = CropUnlockData.Conditions.Find(c => c.cropIndex == cropIndex);
        if (cond == null)
        {
            Debug.Log("No unlock condition found for crop index " + cropIndex);
            return false;
        }

        var counts = SaveManager.Instance.nowPlayer.CropHarvestCount;
        foreach (var req in cond.requirements)
        {
            if (req.targetCropIndex >= counts.Count) return false;
            if (counts[req.targetCropIndex] < req.requiredCount) return false;
        }
        return true;
    }

    private void Unlock()
    {
        isLocked = false;
        lockImage.SetActive(false);
    }
}
