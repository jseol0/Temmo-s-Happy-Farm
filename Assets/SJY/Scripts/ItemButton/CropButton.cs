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
        if (baseData == null) return;

        // 현재 PlayerData에 구독 + 최신 값 동기화
        if (SaveManager.Instance != null && SaveManager.Instance.nowPlayer != null)
        {
            SaveManager.Instance.nowPlayer.OnCropCountChanged += HandleCropCountChanged;
            currentCount.text = SaveManager.Instance.nowPlayer.CropCount[baseData.index].ToString();
        }
    }

    private void OnDisable()
    {
        // 구독 해제 (UI가 꺼진 동안 이벤트 받지 않음)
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
            growTime.text = cropData.TimeToGrow.ToString();
        }
        else
        {
            Debug.LogError("CropButton can only handle CropData.");
        }

        if (baseData.index == 0)
        {
            isLocked = false;
            lockImage.SetActive(false);
        }
        else
        {
            isLocked = true;
            lockImage.SetActive(true);
        }

        if (toolTip == null)
        {
            toolTip = GameObject.Find("ToolTip");
            toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
        }
    }

    // PlayerData가 로드되면 호출됨
    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        // PlayerData 이벤트 재구독
        playerData.OnCropCountChanged += HandleCropCountChanged;

        // 최신 값 갱신
        currentCount.text = playerData.CropCount[baseData.index].ToString();
    }

    // CropCount 값이 변경될 때 호출
    private void HandleCropCountChanged(int index)
    {
        if (baseData.index == index)
        {
            currentCount.text = SaveManager.Instance.nowPlayer.CropCount[baseData.index].ToString();
        }
    }
}
