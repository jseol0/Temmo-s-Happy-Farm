using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FruitButton : ItemButton
{
    [Header("과일")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public TextMeshProUGUI growTime;

    public TextMeshProUGUI cost1;
    public TextMeshProUGUI cost2;
    public Image cost1Icon;
    public Image cost2Icon;

    public Sprite goldIcon;
    public Sprite cropIcon;
    public Sprite treeIcon;

    private int? cost1Index;
    private int? cost2Index;

    private BuildingData treeData;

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

        EventManager.AddListener<FruitCountChanged>(HandleFruitCountChanged);
        currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[baseData.index].ToString();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<FruitCountChanged>(HandleFruitCountChanged);
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.FruitData)
        {
            FruitData fruitData = (FruitData)data;
            currentCount.text = SaveManager.Instance.nowPlayer.FruitCount[data.index].ToString();
            point.text = data.SellPrice.ToString();
            growTime.text = ((int)fruitData.TimeToGrow / 60).ToString() + "M " + ((int)fruitData.TimeToGrow % 60).ToString() + "S";

            treeData = DataManager.Instance.GetBuildingDataByFruitType(fruitData.type);
            if (treeData.IncrementalPriceData != null)
            {
                EventManager.AddListener<BuildingCountChanged>(OnBuildingCostChanged);
                for (int i = 0; i < 3; i++)
                {
                    baseData.Cost[i] = treeData.Cost[i];
                }
            }
            SetCostUI();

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
        EventManager.AddListener<FruitCountChanged>(HandleFruitCountChanged);

        currentCount.text = playerData.FruitCount[baseData.index].ToString();
        bool unlocked = playerData.UnlockedFruits[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    private void HandleFruitCountChanged(FruitCountChanged e)
    {
        if (e.index == baseData.index)
        {
            currentCount.text = e.newCount.ToString();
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

        var counts = SaveManager.Instance.nowPlayer.FruitHarvestCount;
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

    private void OnBuildingCostChanged(BuildingCountChanged e)
    {
        if (treeData != null && treeData.type == e.data.type)
        {
            for (int i = 0; i < 3; i++)
            {
                baseData.Cost[i] = treeData.Cost[i];
            }
            SetCostUI();
        }
    }

    private void SetCostUI()
    {
        // 초기화
        cost1.gameObject.SetActive(false);
        cost2.gameObject.SetActive(false);
        cost1Icon.gameObject.SetActive(false);
        cost2Icon.gameObject.SetActive(false);

        cost1.text = "";
        cost2.text = "";
        cost1Index = null;
        cost2Index = null;

        if (baseData?.Cost == null || baseData.Cost.Length == 0) return;

        int filled = 0;

        for (int i = 0; i < baseData.Cost.Length && filled < 2; i++)
        {
            float value = baseData.Cost[i];
            if (!Mathf.Approximately(value, 0f))
            {
                if (filled == 0)
                {
                    cost1.text = value.ToString();
                    cost1.gameObject.SetActive(true);
                    SetCostIcon(cost1Icon, i);
                    cost1Index = i;
                }
                else // filled == 1
                {
                    cost2.text = value.ToString();
                    cost2.gameObject.SetActive(true);
                    SetCostIcon(cost2Icon, i);
                    cost2Index = i;
                }
                filled++;
            }
        }
    }

    private void SetCostIcon(Image iconImage, int index)
    {
        Sprite sprite = null;
        switch (index)
        {
            case 0: sprite = goldIcon; break;
            case 1: sprite = cropIcon; break;
            case 2: sprite = treeIcon; break;
            default: sprite = null; break;
        }

        if (sprite != null)
        {
            iconImage.sprite = sprite;
            iconImage.gameObject.SetActive(true);
        }
        else
        {
            iconImage.gameObject.SetActive(false);
        }
    }
}