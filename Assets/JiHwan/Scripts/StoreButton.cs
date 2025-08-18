using TMPro;
using UnityEngine;

public class StoreButton : ItemButton
{
    [Header("포션")]
    public TextMeshProUGUI currentCount;
    public TextMeshProUGUI point;
    public SlideToggle saleToggle;

    private PotionData potionData;
    private int lastPotionCount;

    private void Update()
    {
        if (saleToggle.isOn)
        {
            int count = SaveManager.Instance.nowPlayer.PotionCount[potionData.index];
            if (count > 0)
            {
                SaveManager.Instance.nowPlayer.SpendPotion(potionData.index, count);
                GameManager.Instance.AddGold(potionData.PriceGold * count);
                currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[potionData.index].ToString();
            }
        }

        int currentPotionCount = SaveManager.Instance.nowPlayer.PotionCount[potionData.index];
        if (currentPotionCount != lastPotionCount)
        {
            lastPotionCount = currentPotionCount;
            currentCount.text = lastPotionCount.ToString();
        }
    }


    public override void SetData(BaseData data)
    {
        base.SetData(data);
        if (data.DataType == DataType.PotionData)
        {
            potionData = (PotionData)data;
            lastPotionCount = SaveManager.Instance.nowPlayer.PotionCount[data.index];
            currentCount.text = lastPotionCount.ToString();
            point.text = potionData.PriceGold.ToString();
        }
        else
        {
            Debug.LogError("PotionButton can only handle PotionData.");
        }

        if (isLocked)
            lockImage.SetActive(true);
    }

    //private IEnumerator SellPotionDelayed(int count)
    //{
    //    yield return new WaitForSeconds(2f);

    //    SaveManager.Instance.nowPlayer.SpendPotion(potionData.index, count);
    //    GameManager.Instance.AddGold(potionData.PriceGold * count);
    //    currentCount.text = SaveManager.Instance.nowPlayer.PotionCount[potionData.index].ToString();
    //    saleToggle.Toggle();
    //}
}
