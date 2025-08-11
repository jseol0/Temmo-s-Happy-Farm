using UnityEngine;

public enum FruitTreeState
{
    Grow,
    ReadyToHarvest,
}
/// <summary>
/// 과일 나무, 프리펩별로 과일타입은 지정돼있음
/// 설치후 Setup 호출
/// 
/// 
/// 캐릭터가 수행 할 작업
/// 과일 수확 중 : Shake(); //수확중에 과일나무 흔들리는 애니메이션 1회 재생, 필요시 일정 간격으로 반복 호출
/// 과일 수확 완료 후 : CompleteHarvest();
/// </summary>
public class FruitTreeController : BuildingEntity
{
    [Header("과일나무 속성")]
    [SerializeField] private GameObject TreeBaseObj;
    [SerializeField] private GameObject TreeAnimationObj;
    [SerializeField] private ProgressBarController barObject;
    [SerializeField] private FruitType type;

    private FruitData fruit;
    private FruitTreeState state;
    private float growTimer;
    private float timeToGrow;
    private float growthPercent;
    private bool isSet;

    public override void SetUp(Vector2 offset)
    {
        base.SetUp(offset);
    }

    protected override void Awake()
    {
        base.Awake();

        anim = TreeAnimationObj.GetComponent<Animator>();
    }

    protected override void Start()
    {
        base.Start();
        SetFruitData();
        SetGrow();
        isSet = true;
    }

    protected override void OnPointerClickEvent()
    {
        base.OnPointerClickEvent();
    }

    protected override void Update()
    {
        if (!isSet) return;
        base.Update();

        if (state == FruitTreeState.Grow)
        {
            growTimer += Time.deltaTime;
            if (growTimer > timeToGrow)
            {
                SetReadyAToHarvest();
            }
            growthPercent = growTimer / timeToGrow;
            barObject.SetBarScale(growthPercent);
        }

        if (state == FruitTreeState.ReadyToHarvest)
        {
        }


        //테스트용
        if (Input.GetKeyDown(KeyCode.J))
        {
            Shake();
        }
            if (Input.GetKeyDown(KeyCode.H))
        {
            CompleteHarvest();
        }
    }

    private void SetFruitData()
    {
        fruit = DataManager.Instance.GetFruitData(type);
        timeToGrow = fruit.TimeToGrow;
    }

    /// <summary>
    /// 과일 성장 완료 후 수확이 준비됐음을 알림
    /// </summary>
    private void SetReadyAToHarvest()
    {
        SetReadyToHarvestAnim();
        // 수확 작업 발생 이벤트 트리거
        TaskManager.Instance.AddTask(new Task(TaskType.Chop, transform.position, gameObject));
    }

    private void SetReadyToHarvestAnim()
    {
        TreeBaseObj.SetActive(false);
        TreeAnimationObj.SetActive(true);
        anim.SetTrigger("Appear");
        state = FruitTreeState.ReadyToHarvest;
        barObject.gameObject.SetActive(false);
    }

    public void Shake()
    {
        if (state == FruitTreeState.ReadyToHarvest)
            anim.SetTrigger("Shake");
    }

    public void CompleteHarvest()
    {
        anim.SetTrigger("Fall");
        Invoke(nameof(SetGrow), 1f);

        //과일 아이템 드랍
        var go = PoolManager.Instance.Get(fruit.Prefab);
        var obj = go.GetComponent<DroppedItemController>();
        obj.SetUp(fruit, transform.position);
        obj.PopUp();
    }

    private void SetGrow()
    {
        SetGrowAnim();

        growTimer = 0f;
        state = FruitTreeState.Grow;
    }

    private void SetGrowAnim()
    {
        barObject.gameObject.SetActive(true);
        TreeBaseObj.SetActive(true);
        TreeAnimationObj.SetActive(false);
    }

    public override object CaptureState()
    {
        var data = new FruitTreeSaveData();
        data.state = this.state;
        data.growTimer = this.growTimer;
        return data;
    }

    public override void RestoreState(object state)
    {
        FruitTreeSaveData data = (FruitTreeSaveData)state;
        this.growTimer = data.growTimer;

        SetFruitData();
        timeToGrow = fruit.TimeToGrow;

        if (data.state == FruitTreeState.Grow)
        {
            TreeAnimationObj.SetActive(false);
            SetGrowAnim();
        }
        else if (data.state == FruitTreeState.ReadyToHarvest)
        {
            SetReadyToHarvestAnim();
        }

        this.state = data.state;
        isSet = true;
    }
}
