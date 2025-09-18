using System.Collections.Generic;
using UnityEngine;

public class ChickenCoopController : BuildingEntity
{

    public int maxChickens;

    private List<ChickenController> chickens = new();
    private int currentChickens;
    public int CurrentChickens => currentChickens;
    private AnimalData chickenData;

    public override object CaptureState()
    {
        ChickenCoopSaveData data = new();

        data.currentChickensNum = currentChickens;
        foreach (var chicken in chickens)
        {
            data.chickenSaveData.Add((ChickenSaveData)chicken.CaptureState());
        }
        return data;
    }

    public override void RestoreState(object state)
    {
        Initialize();
        MarkCompleted();
        ChickenCoopSaveData data = (ChickenCoopSaveData)state;

        for (int i = 0; i < data.currentChickensNum; i++)
        {
            TryAddChicken();
            chickens[i].RestoreState(data.chickenSaveData[i], gameObject);
        }
    }

    public bool TryAddChicken()
    {
        if (!isBuildCompleted) return false;

        if (currentChickens >= maxChickens)
        {
            Debug.Log($"{name} 최대 닭 제한 초과");
            return false;
        }

        var go = Instantiate(chickenData.Prefab, transform.position, Quaternion.identity);
        var chicken = go.GetComponent<ChickenController>();
        if (chicken != null)
        {
            chicken.SetUp(gameObject);
            chickens.Add(chicken);
            currentChickens++;
            BuildManager.Instance.AddChicken();
            return true;
        }
        else
        {
            Debug.LogWarning("닭 데이터 및 프리펩 체크 필요");
            return false;
        }

    }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Initialize()
    {
        // 데이터매니저에서 닭 데이터 가져오기
        chickenData = DataManager.Instance.GetAnimalData(AnimalType.Chicken);
        //BuildManager.Instance.AddBuildingList(this.gameObject);
    }

    protected override void Start()
    {
        base.Start();
    }


    protected override void OnDestroy()
    {
        base.OnDestroy();
        foreach (var chicken in chickens)
        {
            if (chicken.gameObject != null)
                Destroy(chicken.gameObject);
        }
    }

    // 닭장은 즉시 삭제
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
        // 닭장은 즉시 이동
        OnReadyToMove();

        // 소속된 닭들의 이동기준위치 및 현재위치 수정
        foreach (var chicken in chickens)
        {
            chicken.UpdateCenterPosition(transform.position);
            chicken.ResetPositionToParent();
        }
    }
}
