using UnityEngine;

public enum FruitTreeState
{
    Grow,
    ReadyToHarvest,
}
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
        SetFruitData();

        TreeAnimationObj.SetActive(false);
        growTimer = 0f;
        timeToGrow = fruit.TimeToGrow;
        state = FruitTreeState.Grow;
        isSet = true;
    }

    protected override void Awake()
    {
        base.Awake();

        anim = TreeAnimationObj.GetComponent<Animator>();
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
    }

    private void SetFruitData()
    {
        fruit = DataManager.Instance.GetFruitData(type);
    }

    /// <summary>
    /// 과일 성장 완료 후 수확이 준비됐음을 알림
    /// </summary>
    private void SetReadyAToHarvest()
    {
        SetReadyToHarvestAnim();
        // 수확 작업 발생 이벤트 트리거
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

    public void Harvest()
    {
        anim.SetTrigger("Fall");
        Invoke(nameof(SetGrow), 1f);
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
