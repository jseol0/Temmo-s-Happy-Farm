using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingButton : ItemButton
{
    [Header("건물")]
    public TextMeshProUGUI buildTime;
    public TextMeshProUGUI cost_gold;
    public TextMeshProUGUI cost_crop;

    public override void SetData(BaseData data)
    {
        base.SetData(data);

        if (data.DataType == DataType.BuildingData)
        {
            BuildingData buildingData = (BuildingData)data;
            buildTime.text = ((int)buildingData.BuildTime / 60).ToString() + "M " + ((int)buildingData.BuildTime % 60).ToString() + "S";

            // 건물 갯수 바뀔때마다 데이터파일의 Cost[]를 바꾸는구조로 리팩토링
            //if (buildingData.IncrementalPriceData == null) // 건물 갯수에 따라 가격변동이 없는 건물
            //{
            cost_gold.text = buildingData.Cost[0].ToString();
            cost_crop.text = buildingData.Cost[1].ToString();
            //}
            //else // 건물 갯수에 따라 가격변동이 있는 건물
            //{
            //    (int gold, int crop, int _) = BuildManager.Instance.GetCostByCurrentNumber(buildingData);
            //    cost_gold.text = gold.ToString();
            //    cost_crop.text = crop.ToString();
            //}

            // 갯수에 따른 가격변동이 있는 버튼은 이벤트 리스너로 등록해서 가격변동시 가격 업데이트
            if (buildingData.IncrementalPriceData != null)
            {
                EventManager.AddListener<BuildingCountChanged>(OnBuildingCountChanged);
            }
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

    private void OnEnable()
    {
        if(baseData != null)
        SetData(baseData);
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<BuildingCountChanged>(OnBuildingCountChanged);
    }

    private void OnBuildingCountChanged(BuildingCountChanged e) 
    {
        var buildingData = baseData as BuildingData;
        if (e.data.type == buildingData.type)
            UpdateCost();
    }

    private void UpdateCost()
    {
        var buildingData = baseData as BuildingData;
        cost_gold.text = buildingData.Cost[0].ToString();
        cost_crop.text = buildingData.Cost[1].ToString();
    }
}
