using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnimalButton : ItemButton
{
    [Header("동물")]
    public TextMeshProUGUI currentCount;
    public Image AnimalItemImage;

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

        EventManager.AddListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);
        currentCount.text = SaveManager.Instance.nowPlayer.CropCount[baseData.index].ToString();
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
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        EventManager.AddListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);
    }

    private void HandlePlayerDataLoaded(PlayerData playerData)
    {
        EventManager.AddListener<AnimalItemCountChanged>(HandleAnimalItemCountChanged);

        // 최신 값 갱신
        currentCount.text = playerData.CropCount[baseData.index].ToString();

        bool unlocked = playerData.UnlockedCrops[baseData.index];
        isLocked = !unlocked;
        lockImage.SetActive(!unlocked);
    }

    private void HandleAnimalItemCountChanged(AnimalItemCountChanged e)
    {
        if (e.index == baseData.index)
        {
            currentCount.text = e.newCount.ToString();
        }
    }
}
