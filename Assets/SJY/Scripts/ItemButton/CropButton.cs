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
        if (baseData == null)
        {
            Debug.LogError("CropButton baseData is null in OnEnable.");
            return;
        }

        //탭이 열릴때마다 이벤트 구독 후 currentCount 값 갱신
        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            SaveManager.Instance.nowPlayer.OnCropCountChanged += HandleCropCountChanged;
            currentCount.text = SaveManager.Instance.nowPlayer.CropCount[baseData.index].ToString();
        }
        else
        {
            Debug.LogError("SaveManager or nowPlayer is null in CropButton OnEnable.");
        }
    }

    private void OnDisable()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            SaveManager.Instance.nowPlayer.OnCropCountChanged -= HandleCropCountChanged;
        }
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

        //이벤트 구독
        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            SaveManager.Instance.nowPlayer.OnCropCountChanged += HandleCropCountChanged;
        }
        else
        {
            Debug.LogError("SaveManager or nowPlayer is null in CropButton OnEnable.");
        }
    }

    // PlayerData가 로드되면 호출됨
    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        // PlayerData 이벤트 재구독
        playerData.OnCropCountChanged += HandleCropCountChanged;

        // 최신 값 갱신
        currentCount.text = playerData.CropCount[baseData.index].ToString();

        bool unlocked = playerData.UnlockedCrops[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    // CropCount 값이 변경될 때 호출
    private void HandleCropCountChanged(int index)
    {
        if (baseData.index == index)
        {
            currentCount.text = SaveManager.Instance.nowPlayer.CropCount[baseData.index].ToString();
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
        if (cond == null) return false;

        var counts = SaveManager.Instance.nowPlayer.CropCount;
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
