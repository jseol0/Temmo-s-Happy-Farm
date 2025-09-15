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

        if (isLocked)
            lockImage.SetActive(true);

        if (SaveManager.Instance.nowPlayer.SalePotion[potionData.index] && !saleToggle.isOn)
            saleToggle.Toggle();
    }

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        EventManager.AddListener<PotionCountChanged>(HandlePotionCountChanged);

        // 최신 값 갱신
        currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[baseData.index].ToString();
    }

    private void HandlePotionCountChanged(PotionCountChanged e)
    {
        if (e.index == baseData.index)
        {
            currentCount.text = e.newCount.ToString();
        }
    }

    private void ToggleSwitch()
    {
        if (SaveManager.Instance.nowPlayer.SalePotion[potionData.index] && !saleToggle.isOn)
            SaveManager.Instance.nowPlayer.SalePotion[potionData.index] = false;
        else if (!SaveManager.Instance.nowPlayer.SalePotion[potionData.index] && saleToggle.isOn)
            SaveManager.Instance.nowPlayer.SalePotion[potionData.index] = true;
    }
}
