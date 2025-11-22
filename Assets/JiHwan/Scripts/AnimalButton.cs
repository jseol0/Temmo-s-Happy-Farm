using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AnimalButton : ItemButton
{
    [Header("동물")]
    public TextMeshProUGUI currentCount;
    public Image AnimalItemImage;

    public TextMeshProUGUI cost_gold;
    public TextMeshProUGUI cost_crop;

    private void Awake()
    {
        SaveManager.Instance.OnPlayerDataLoaded += HandlePlayerDataLoaded;
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.OnPlayerDataLoaded -= HandlePlayerDataLoaded;


        EventManager.RemoveListener<AnimalCountChanged>(OnAnimalCountChanged);
    }

    private void OnEnable()
    {
        if (baseData == null) return;

        EventManager.AddListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);
        currentCount.text = SaveManager.Instance.nowPlayer.AnimalItemCount[baseData.index].ToString();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);
    }

    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.AnimalData)
        {
            AnimalData animalData = (AnimalData)data;
            currentCount.text = SaveManager.Instance.nowPlayer.AnimalItemCount[data.index].ToString();
            AnimalItemImage.sprite = animalData.DroppedItemData.Icon;

            int count = animalData.Type switch
            {
                AnimalType.Chicken => BuildManager.Instance.ChickenCount,
                AnimalType.Cow => BuildManager.Instance.CowCount,
                _ => 0
            };

            (int gold, int crop, int _) = animalData.IncrementalPriceData.GetCost(count);
            baseData.Cost[0] = gold;
            baseData.Cost[1] = crop;

            cost_gold.text = animalData.Cost[0].ToString();
            cost_crop.text = animalData.Cost[1].ToString();

            if (animalData.IncrementalPriceData != null)
            {
                EventManager.AddListener<AnimalCountChanged>(OnAnimalCountChanged);
            }
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        EventManager.AddListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);
    }



    private void OnAnimalCountChanged(AnimalCountChanged e)
    {
        if (baseData == null) return;
        AnimalData animalData = baseData as AnimalData;
        if (e.Type == animalData.Type)
        {
            (int gold, int crop, int _) = animalData.IncrementalPriceData.GetCost(e.Count);
            baseData.Cost[0] = gold;
            baseData.Cost[1] = crop;

            cost_gold.text = animalData.Cost[0].ToString();
            cost_crop.text = animalData.Cost[1].ToString();
        }
    }
    protected override void Purchase()
    {
        AnimalData animalData = baseData as AnimalData;
        int count = animalData.Type switch
        {
            AnimalType.Chicken => BuildManager.Instance.ChickenCount,
            AnimalType.Cow => BuildManager.Instance.CowCount,
            _ => 0
        };

        if (count > 0) count--; // 구매버튼을 누르면 동물이 먼저 생성되고 가격계산을 해야하기때문에

        (int gold, int crop, int _) = animalData.IncrementalPriceData.GetCost(count);

        int[] tmpCost = new int[3];
        tmpCost[0] = gold;
        tmpCost[1] = crop;
        tmpCost[2] = 0;

        for (int i = 0; i < tmpCost.Length; i++)
        {
            int costValue = tmpCost[i];
            if (costValue > 0)
            {
                if (i == 0) // 골드
                    GameManager.Instance.SpendGold(costValue);
                else if (i == 1) // 작물 포인트
                    GameManager.Instance.SpendCropPoint(costValue);
                else if (i == 2) // 나무 포인트
                    GameManager.Instance.SpendTreePoint(costValue);
            }
        }
    }


    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        EventManager.AddListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);

        // 최신 값 갱신
        currentCount.text = playerData.AnimalItemCount[baseData.index].ToString();

        //bool unlocked = playerData.UnlockedCrops[baseData.index];
        //isLocked = !unlocked;
        //lockImage.SetActive(!unlocked);
    }

    private void HandleAnimalItemCountChanged(AnimalItemCountChanged e)
    {
        if (e.index == baseData.index)
        {
            currentCount.text = e.newCount.ToString();
        }
    }
}
