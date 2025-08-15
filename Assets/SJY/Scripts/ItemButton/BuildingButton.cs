using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingButton : ItemButton
{
    [Header("건물")]
    public TextMeshProUGUI buildTimeM;
    public TextMeshProUGUI buildTimeS;

    public TextMeshProUGUI cost1;
    public TextMeshProUGUI cost2;
    public Image cost1Icon;
    public Image cost2Icon;

    public Sprite goldIcon;
    public Sprite cropIcon;
    public Sprite treeIcon;

    private int? cost1Index;
    private int? cost2Index;

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.BuildingData)
        {
            BuildingData buildingData = (BuildingData)data;
            buildTimeM.text = (buildingData.BuildTime / 60f).ToString();
            buildTimeM.text = (buildingData.BuildTime % 60f).ToString();

            SetCostUI();
        }
        else
        {
            Debug.LogError("BuildingButton can only handle BuildingData.");
        }

        if (isLocked)
            lockImage.SetActive(true);

        if (toolTip == null)
        {
            toolTip = GameObject.Find("ToolTip");
            toolTip.GetComponent<ToolTip>().UpdateToolTip(baseData);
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
