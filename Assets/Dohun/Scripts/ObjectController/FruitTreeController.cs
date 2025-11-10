using UnityEngine;
using System.Collections.Generic;

public enum FruitTreeState
{
    Grow,
    ReadyToHarvest,
    WaitingPickUp,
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
    [SerializeField] private Transform iconAnchor;

    private FruitData fruit;
    private FruitTreeState state;
    private float growTimer;
    private float timeToGrow;
    private float growthPercent;
    private bool isSet;

    // 드롭된 아이템을 추적하고, 픽업되면 나무가 다시 자라게 하는 리스트
    private List<DroppedItemController> droppedItems = new List<DroppedItemController>();

    private FarmIconDisplay farmIconDisplay;

    public override void SetUp(Vector2 offset)
    {
        base.SetUp(offset);
        SetFruitData();
        SetGrow();
        isSet = true;
        barObject.SetBar(false);
    }

    protected override void Awake()
    {
        base.Awake();

        anim = TreeAnimationObj.GetComponent<Animator>();
        barObject.SetBar(false);
    }

    protected override void Start()
    {
        base.Start();
        //SetFruitData();
        //SetGrow();
        //isSet = true;
        farmIconDisplay = BuildManager.Instance.GetFarmIconDisplay();
        Debug.Log("start 끝");
    }

    protected void ResetAll()
    {
        growTimer = 0f;
        isSet = false;
        barObject.SetBar(false);
        Debug.Log("resetall 끝");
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
        //if (Input.GetKeyDown(KeyCode.J))
        //{
        //    Shake();
        //}
        //if (Input.GetKeyDown(KeyCode.H))
        //{
        //    CompleteHarvest();
        //}
    }

    private void SetFruitData()
    {
        fruit = DataManager.Instance.GetFruitData(type);
        timeToGrow = fruit.TimeToGrow;
        Debug.Log($"{name} 과일 설정 됨 {fruit.NameString}");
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

        // Invoke(nameof(SetGrow), 1f);

        DropFruit();
        SetGrowAnim();
        state = FruitTreeState.WaitingPickUp;
    }

    private void DropFruit()
    {
        //과일 아이템 드랍
        var go = PoolManager.Instance.Get(fruit.Prefab);
        var obj = go.GetComponent<DroppedItemController>();
        obj.SetUp(fruit, transform.position);
        obj.PopUp();

        // 아이템에 상위 FruitTreeController를 참조하도록 설정
        obj.ownerFruitTree = this;

        // 아이템이 드롭될 때, droppedItems 리스트에 추가
        droppedItems.Add(obj);

        // 드롭된 아이템에 대한 픽업 태스크를 생성하여 큐에 추가합니다.
        TaskManager.Instance.AddTask(new Task(TaskType.Pickup, obj.transform.position, obj.gameObject));
    }

    private void SetGrow()
    {
        // 성장 시작 전에 파괴/이동 체크
        if (buildingState == BuildingState.DestroyQueued)
        {
            DestroySelf();
            return;
        }
        else if (buildingState == BuildingState.MoveQueued)
        {
            OnReadyToMove();
        }

        SetGrowAnim();

        growTimer = 0f;
        state = FruitTreeState.Grow;
    }

    private void SetGrowAnim()
    {
        //barObject.gameObject.SetActive(true);
        TreeBaseObj.SetActive(true);
        TreeAnimationObj.SetActive(false);
    }

    public override object CaptureState()
    {
        var data = new FruitTreeSaveData();
        data.state = this.state;
        data.growTimer = this.growTimer;
        data.CommonData = CaptureCommonState();
        return data;
    }

    public override void RestoreState(object state)
    {
        ResetAll();
        FruitTreeSaveData data = (FruitTreeSaveData)state;

        SetFruitData();
        timeToGrow = fruit.TimeToGrow;

        if (data.state == FruitTreeState.Grow)
        {
            TreeAnimationObj.SetActive(false);
            this.growTimer = data.growTimer;
            SetGrowAnim();
        }
        else if (data.state == FruitTreeState.ReadyToHarvest)
        {
            SetReadyAToHarvest();
        }
        else if (data.state == FruitTreeState.WaitingPickUp)
        {
            //수확 후 아이템 픽업을 기다리는 상태였다면 
            DropFruit();
        }

        this.state = data.state;

        RestoreCommonState(data.CommonData);
        isSet = true;
    }

    public void NotifyItemPickedUp(DroppedItemController item)
    {
        droppedItems.Remove(item);

        // 모든 드롭 아이템이 운반 완료되었는지 확인
        if (droppedItems.Count == 0)
        {
            // 모든 아이템이 운반 완료되면 성장 시작
            SetGrow();
        }
    }

    private void SetFruitIcon()
    {
        if (farmIconDisplay == null)
        {
            return;
        }
        if(fruit != null)
            farmIconDisplay.SetIcon(iconAnchor.position, fruit.Icon);
    }

    protected override void OnPointerEnterEvent()
    {
        base.OnPointerEnterEvent();
        if (state == FruitTreeState.Grow)
            barObject.SetBar(true);
        if(fruit != null)
            SetFruitIcon();
    }

    protected override void OnPointerExitEvent()
    {
        base.OnPointerExitEvent();
        if (barObject.enabled)
            barObject.SetBar(false);
        if(farmIconDisplay != null)
            farmIconDisplay.TurnOffIcon();
    }

    public override void EnterDestroySequence()
    {
        base.EnterDestroySequence();

        // 성장중일때는 즉시 삭제 가능
        if (state == FruitTreeState.Grow)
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

        // 성장중일때는 즉시 이동 가능
        if (state == FruitTreeState.Grow)
            OnReadyToMove();
    }
}
