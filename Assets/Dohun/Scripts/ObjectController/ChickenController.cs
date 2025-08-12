using UnityEngine;

public enum ChickenState { None, BabyChick, Chicken }

public class ChickenController : AnimalController
{
    private float spawnTime;
    private float spawnTimer = 0f;
    private float growTime;
    private float growTimer = 0f;

    [SerializeField] private AnimatorOverrideController chickenAOC;

    private ChickenCoopController chickenCoop;
    private ChickenState state = ChickenState.None;

    private AnimalData data;
    public AnimalItemData EggData; // private로 하고 데이터매니저를 통해서 Egg 가져올것

    private void Start()
    {
    }

    protected override void Update()
    {
        if (state == ChickenState.None) return;

        base.Update();

        switch (state)
        {
            case ChickenState.BabyChick:
                GrowSequence();
                break;
            case ChickenState.Chicken:
                SpawnEggSequence();
                break;
        }
    }

    /// <summary>
    /// 병아리 상태에서 닭이 될때까지 update마다 호출되는 성장 시퀀스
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
    /// 성장 타이머가 끝나면 성장 애니메이션 재생
    /// </summary>
    private void Grow()
    {
        state = ChickenState.None;
        anim.SetTrigger("Grow");
    }

    /// <summary>
    /// 성장 애니매이션이 끝나면 성장 처리
    /// </summary>
    private void OnGrowComplete()
    {
        // 애니메이션클립 오버라이드
        anim.runtimeAnimatorController = chickenAOC;

        state = ChickenState.Chicken;
        Debug.Log($"{name} : 성장 완료");
    }

    /// <summary>
    /// 닭 상태에서 일정 시간마다 알을 낳는 시퀀스
    /// </summary>
    private void SpawnEggSequence()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer > spawnTime)
        {
            SpawnEgg();
            spawnTimer = 0f;
        }
    }

    private void SpawnEgg()
    {
        var go = PoolManager.Instance.Get(EggData.Prefab);
        var egg = go.GetComponent<DroppedItemController>();
        egg.SetUp(EggData, transform.position);

        // 아이템 픽업 태스크 생성
        Task pickupTask = new Task(TaskType.Pickup, go.transform.position, go);
        TaskManager.Instance.AddTask(pickupTask);
    }

    public override void SetUp(GameObject go)
    {
        Initialize(go);

        this.spawnTime = data.SpawnTime;
        this.growTime = data.GrowTime;
        this.moveRange = data.MoveRange;
        this.moveSpeed = data.MoveSpeed;
        this.movePeriod = data.MovePeriod;

        state = ChickenState.BabyChick;
    }

    private void Initialize(GameObject go)
    {
        centerPos = go.transform.position;
        chickenCoop = go.GetComponent<ChickenCoopController>();
        if (chickenCoop == null)
            Debug.LogWarning($"{go.name} is not a chicken coop");
        data = DataManager.Instance.GetAnimalData(AnimalType.Chicken);
        EggData = data.DroppedItemData;
    }

    public override object CaptureState()
    {
        ChickenSaveData data = new()
        {
            SpawnTimer = spawnTimer,
            GrowTimer = growTimer,
            State = state,
            Position = transform.position,
            Destination = this.destination,
            IsMoving = isMoving,
            MoveTimer = moveTimer,
        };

        return data;
    }

    public override void RestoreState(object state, GameObject go)
    {
        ChickenSaveData data = (ChickenSaveData)state;

        Initialize(go);
        spawnTimer = data.SpawnTimer;
        growTimer = data.GrowTimer;
        this.state = data.State;
        isMoving = data.IsMoving;
        this.destination = data.Destination;
        this.transform.position = data.Position;
        this.moveTimer = data.MoveTimer;

        if (this.state == ChickenState.Chicken)
        {
            anim.runtimeAnimatorController = chickenAOC;
        }

        if(data.IsMoving)
        {
            anim.SetBool("Move", true);
        }
    }
}
