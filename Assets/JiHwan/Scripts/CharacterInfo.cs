using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterInfo : MonoBehaviour
{
    [Header("스탯")]
    [SerializeField] private int[] Stats = new int[] { 0, 0, 0 }; // 0: 물통 크기, 1: 속도, 2: 운반

    [Header("게이지 UI")]
    public GameObject WaterGaugePanel;
    //public GameObject SpeedGaugePanel;
    //public GameObject CarryGaugePanel;
    private Image[] WaterGauges;
    //private Image[] SpeedGauges;
    //private Image[] CarryGauges;
    
    public Sprite GaugeFullSprite; // 꽉 찬 게이지 이미지

    public void Awake()
    {
        WaterGauges = WaterGaugePanel.GetComponentsInChildren<Image>();
        //SpeedGauges = SpeedGaugePanel.GetComponentsInChildren<Image>();
        //CarryGauges = CarryGaugePanel.GetComponentsInChildren<Image>();
    }

    public void UpgradeStat(int statIndex)
    {
        if (statIndex < 0 || statIndex >= Stats.Length)
        {
            Debug.LogError("Invalid stat index");
            return;
        }

        if (Stats[statIndex] < 5)
        {
            Stats[statIndex]++;
            UpdateGaugeUI(statIndex);
        }
    }
    private void UpdateGaugeUI(int statIndex)
    {
        switch (statIndex)
        {
            case 0:
                WaterGauges[Stats[statIndex] - 1].sprite = GaugeFullSprite;
                break;
            //case 1:
            //    SpeedGauges[Stats[statIndex] - 1].sprite = GaugeFullSprite;
            //    break;
            //case 2:
            //    CarryGauges[Stats[statIndex] - 1].sprite = GaugeFullSprite;
            //    break;
            default:
                Debug.LogError("Invalid stat index for UI update");
                return;
        }
    }
}
