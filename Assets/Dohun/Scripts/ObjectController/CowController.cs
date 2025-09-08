using UnityEngine;


public enum CowState { None, Baby, Adult }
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
    private bool isWatered = false;

    private AnimalData data;
    public AnimalItemData milkData;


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

        switch (state)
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

        isAdult = true;
        state = CowState.Adult;
        Debug.Log($"{name} : 성장 완료");

        GoToTrough();
    }


    private void SpawnMilkSequence()
    {
        if (!isWatered) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnTime)
        {
            SpawnMilk();
            spawnTimer = 0;
            isWatered = false;
            GoToTrough();
        }
    }

    private void GoToTrough()
    {
        isGoingToWater = true;

        float randX = Random.Range(-1f, 1f);
        float randY = Random.Range(-1f, 1f);
        Vector3 randDirVector = new Vector3(randX, randY, 0).normalized;
        float radius = 0.7f;

        Vector2 waterPos = cowWaterTrough.transform.position + randDirVector * radius; // 주변범위로 범위 조정
        Debug.Log("물통주변으로 이동시작");
        StartMove(waterPos);
    }

    private void SpawnMilk()
    {
        var go = PoolManager.Instance.Get(milkData.Prefab);
        var milk = go.GetComponent<DroppedItemController>();
        milk.SetUp(milkData, transform.position);

        // 아이템 픽업 태스크 생성
        Task pickupTask = new Task(TaskType.Pickup, go.transform.position, go);
        TaskManager.Instance.AddTask(pickupTask);
    }


    protected override void CheckStopStatus()
    {
        base.CheckStopStatus();
        if (!isGoingToWater) return;

        // 물마시기 시도
        if (cowWaterTrough.TryDrinkWater())
        {
            Debug.Log($"{name} 물 마심");
            isWatered = true;
        }
        else
        {
            // 물이 없어서 못마신 경우 물통에 물이 차면 트리거되는 이벤트 구독
            EventManager.AddListener<WateredTrough>(OnWateredTrough);
        }
            isGoingToWater = false;
        
        // 물 마시고 랜덤이동
        Invoke(nameof(StartMove), 0.4f);
    }

    private void OnWateredTrough(WateredTrough e)
    {
        Debug.Log("물채우기 이벤트 수신");
        Debug.Log($"이벤트로 받은 물통 : {e.Trough.name}, {e.Trough.GetInstanceID()}");
        Debug.Log($"지금 소가 소속된 물통 : {cowWaterTrough.gameObject.name}, {cowWaterTrough.gameObject.GetInstanceID()}");
        if (e.Trough == cowWaterTrough.gameObject)
        {
            GoToTrough();
            EventManager.RemoveListener<WateredTrough>(OnWateredTrough);
        }
    }

    public override object CaptureState()
    {
        CowSaveData saveData = new()
        {
            SpawnTimer = spawnTimer,
            GrowTimer = growTimer,
            State = this.state,
            IsGoingToWater = isGoingToWater,
            IsMoving = isMoving,
            Destination = destination,
            MoveTimer = moveTimer,
            FlipX = sr.flipX,
            IsWatered = isWatered,
        };

        return saveData;
    }

    public override void RestoreState(object state, GameObject go)
    {
        SetUp(go);
        CowSaveData saveData = (CowSaveData)state;

        spawnTimer = saveData.SpawnTimer;
        growTimer = saveData.GrowTimer;
        this.state = saveData.State;
        isGoingToWater = saveData.IsGoingToWater;
        isMoving = saveData.IsMoving;
        destination = saveData.Destination;
        moveTimer = saveData.MoveTimer;
        sr.flipX = saveData.FlipX;
        isWatered = saveData.IsWatered;

        if(this.state == CowState.Adult)
        {
            anim.runtimeAnimatorController = adultCowAOC;
        }

        if (saveData.IsMoving)
            anim.SetBool("Move", true);

        if(!isWatered && !isGoingToWater) // 로드했을 때 물도 안마셨고 물마시러 가는중도 아니면 물채우기 이벤트 리스너 등록
        {
            EventManager.AddListener<WateredTrough>(OnWateredTrough);
        }


    }

    private void OnDisable()
    {
        EventManager.RemoveListener<WateredTrough>(OnWateredTrough);
    }
}
