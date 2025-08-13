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

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.FruitData)
        {
            FruitData fruitData = (FruitData)data;
            currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[data.index].ToString();
            point.text = data.SellPrice.ToString();
            growTime.text = fruitData.TimeToGrow.ToString();
        }
        else
        {
            Debug.LogError("FruitButton can only handle FruitData.");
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

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        playerData.OnFruitCountChanged += HandleFruitCountChanged;

        currentCount.text = playerData.FruitCount[baseData.index].ToString();
    }

    private void HandleFruitCountChanged(int index)
    {
        if (baseData.index == index)
        {
            currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[baseData.index].ToString();
        }
    }
}
