using System.Collections.Generic;
using UnityEngine;

public class CowWaterTroughController : BuildingEntity
{
    public int maxCows;
    public List<Sprite> sprites = new();

    private List<CowController> cows = new();
    private int currentCows;
    public int CurrentCows => currentCows;
    private AnimalData cowData;

    private int remainingWater = 10;

    public bool TryAddCow()
    {
        if (!isBuildCompleted) return false;

        if (currentCows >= maxCows)
        {
            Debug.LogWarning($"{name} 최대 소 제한 초과");
            return false;
        }

        var go = Instantiate(cowData.Prefab, transform.position, Quaternion.identity);
        if (go.TryGetComponent<CowController>(out var cow))
        {
            cow.SetUp(gameObject);
            cows.Add(cow);
            currentCows++;
            BuildManager.Instance.AddCow();
            return true;
        }
        else
        {
            Debug.Log("소 데이터 및 프리펩 체크 필요");
            return false;
        }
    }

    protected override void Initialize()
    {
        // 데이터매니저에서 소 데이터 가져오기
        cowData = DataManager.Instance.GetAnimalData(AnimalType.Cow);
        remainingWater = 10;
        //sr.sprite = sprites[0];
        //BuildManager.Instance.AddBuildingList(this.gameObject);
    }

    /// <summary>
    /// 소가 물마시기 시도
    /// </summary>
    /// <returns></returns>
    public bool TryDrinkWater()
    {
        Debug.Log($"물마시기 시도 : 남은 물 {remainingWater}");
        if (remainingWater <= 0) return false;


        remainingWater--;
        ChangeSpriteByRemainingWater();
        if (remainingWater <= 0)
        {
            // 물 마신 후 물이 떨어졌으면 물채우기 task 생성
            Task fillTroughTask = new Task(TaskType.FillTrough, transform.position, gameObject);
            TaskManager.Instance.AddTask(fillTroughTask);
        }
        return true;
    }

    /// <summary>
    /// 캐릭터가 물 채우기
    /// </summary>
    public void Water()
    {
        remainingWater = 10;
        ChangeSpriteByRemainingWater();

        if (buildingState == BuildingState.MoveQueued) OnReadyToMove();
        // 물 채워짐 이벤트 트리거
        EventManager.Trigger(new WateredTrough(this.gameObject));
    }

    private void ChangeSpriteByRemainingWater()
    {
        if (remainingWater >= 6)
            sr.sprite = sprites[0];
        else if (remainingWater > 0 && remainingWater < 6)
            sr.sprite = sprites[1];
        else
            sr.sprite = sprites[2];
    }


    public override object CaptureState()
    {
        CowWaterTroughSaveData data = new()
        {
            RemainingWater = this.remainingWater,
        };
        data.CowSaveDataList = new();
        foreach (var cow in cows)
        {
            data.CowSaveDataList.Add((CowSaveData)cow.CaptureState());
        }

        data.CommonData = CaptureCommonState();
        return data;
    }

    public override void RestoreState(object state)
    {
        Initialize();
        MarkCompleted();
        CowWaterTroughSaveData data = (CowWaterTroughSaveData)state;
        remainingWater = data.RemainingWater;
        ChangeSpriteByRemainingWater();

        // 물이 0인 상태였다면 물주기 task 생성
        if (remainingWater <= 0)
        {
            Task fillTroughTask = new Task(TaskType.FillTrough, transform.position, gameObject);
            TaskManager.Instance.AddTask(fillTroughTask);
        }

        for (int i = 0; i < data.CowSaveDataList.Count; i++)
        {
            TryAddCow();
            cows[i].RestoreState(data.CowSaveDataList[i], gameObject);
        }

        RestoreCommonState(data.CommonData);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        foreach (var cow in cows)
        {
            if (cow.gameObject != null)
                Destroy(cow.gameObject);
        }
    }

    // 소 물통은 즉시 삭제
    public override void EnterDestroySequence()
    {
        DestroySelf();
    }

    public override void DestroySelf()
    {
        base.DestroySelf();
        Destroy(gameObject);
    }

    public override void EnterMoveSequence(ConstructionFieldController field)
    {
        base.EnterMoveSequence(field);

        if (remainingWater > 0)
            OnReadyToMove();


    }

    public override void OnReadyToMove()
    {
        base.OnReadyToMove();
        foreach (var cow in cows)
        {
            cow.UpdateCenterPosition(transform.position);
            cow.ResetPositionToParent();
        }
    }
}
