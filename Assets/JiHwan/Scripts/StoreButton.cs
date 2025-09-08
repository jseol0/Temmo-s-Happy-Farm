using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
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
        if (saleToggle.isOn)
        {
            int count = SaveManager.Instance.nowPlayer.PotionCount[potionData.index];
            if (count > 0)
            {
                SaveManager.Instance.nowPlayer.SpendPotion(potionData.index, count);
                GameManager.Instance.AddGold(potionData.PriceGold * count);
                TryGetCharacterPoint();
            }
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
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        if (isLocked)
            lockImage.SetActive(true);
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

    // 확률로 포션 판매시 ChracterPoint 획득
    private void TryGetCharacterPoint()
    {
        int chance = Random.Range(1, 101);
        if (chance <= 100) // 20%
        {
            int value = 1;  // 얻을 포인트       얻을 포인트도 랜덤으로?
            GameManager.Instance.AddCharacterPoint(value);
            Debug.Log($"포션 판매로 {value} 캐릭터 포인트 획득");
        }
    }
}
