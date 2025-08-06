using UnityEditor.U2D.Aseprite;
using UnityEngine;


public enum CowState { None, Baby, Adult}
public class CowController : AnimalController
{
    private float spawnTime;
    private float spawnTimer = 0f;
    private float growTime;
    private float growTimer = 0f;

    [SerializeField] private AnimatorOverrideController adultCowAOC;

    private CowWaterTroughController cowWaterTrough;
    private CowState state = CowState.None;
    private bool isGoingToWater = false;

    private AnimalData data;
    public DroppedItemData milkData;

    public override object CaptureState()
    {
        throw new System.NotImplementedException();
    }

    public override void RestoreState(object state, GameObject go)
    {
        throw new System.NotImplementedException();
    }

    public override void SetUp(GameObject go)
    {
        centerPos = go.transform.position;
        cowWaterTrough = go.GetComponent<CowWaterTroughController>();
        if (cowWaterTrough == null)
        {
            Debug.LogWarning($"{go.name} 소 물통 프리펩 확인 필요");
        }

        data = DataManager.Instance.GetAnimalData(AnimalType.Cow);
        milkData = data.DroppedItemData;

        this.spawnTime = data.SpawnTime;
        this.growTime = data.GrowTime;
        this.moveRange = data.MoveRange;
        this.moveSpeed = data.MoveSpeed;
        this.movePeriod = data.MovePeriod;

        state = CowState.Baby;
    }

    protected override void Update()
    {
        if (state == CowState.None) return;

        base.Update();

        switch(state)
        {
            case CowState.Baby:
                GrowSequence();
                break;
            case CowState.Adult:
                SpawnMilkSequence();
                break;
        }
    }
    /// <summary>
    /// 새끼 소 상태에서 어른 소가 될때까지 update마다 호출되는 성장 시퀀스
    /// </summary>
    private void GrowSequence()
    {
        growTimer += Time.deltaTime;
        if (growTimer > growTime)
        {
            Grow();
            growTimer = 0f;
        }
    }

    /// <summary>
    /// 소는 성장 애니메이션이 없어서 바로 성장
    /// </summary>
    private void Grow()
    {
        // 애니메이션클립 오버라이드
        anim.runtimeAnimatorController = adultCowAOC;

        state = CowState.Adult;
        Debug.Log($"{name} : 성장 완료");
    }


    private void SpawnMilkSequence()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnTime)
        {
            GoToTrough();
            spawnTimer = 0;
        }
    }
    
    private void GoToTrough()
    {
        isGoingToWater = true;

        float randX = Random.Range(-1f, 1f);
        float randY = Random.Range(-1f, 1f);
        Vector3 randDirVector = new Vector3(randX, randY,0).normalized;
        float radius = 0.7f;

        Vector2 waterPos = cowWaterTrough.transform.position + randDirVector * radius; // 주변범위로 범위 조정
        StartMove(waterPos);
    }

    private void SpawnMilk()
    {
        var go = PoolManager.Instance.Get(milkData.Prefab);
        var milk = go.GetComponent<DroppedItemController>();
        milk.SetUp(milkData, transform.position);
    }

    
    protected override void CheckStopStatus()
    {
        if (!isGoingToWater) return;

        // 물마시기 시도
        if (cowWaterTrough.TryDrinkWater())
        {
            Debug.Log($"{name} 물 마심");
            SpawnMilk();
        }
        isGoingToWater = false;
    }
}
