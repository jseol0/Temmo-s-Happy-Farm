using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 작물을 기르는 농장 컨트롤러
/// 생성 시 초기화 따로 필요 없음
/// 
/// 매니저에서 사용할 메서드
/// 씨앗 변경 : SetNextCrop(Croptype type)
/// 
/// 캐릭터가 수행 할 작업
/// 씨앗 심기 완료 후 : CompletePlantSeed();
/// 물 주기 완료 후 : CompleteWatering();
/// 수확 완료 후 : CompleteHarvest();
/// </summary>
public enum FarmState
{
    None, // 건설 직후 아무것도 안하는 상태
    CropSelected, // 작물 종류를 선택해서 심어지길 기다리는 상태
    Growing, // 작물이 성장중인 상태
    ReadyToHarvest, // 성장이 끝나서 수확을 기다리는 상태
    WaitingPickUp, // 드랍된 작물이 픽업되길 기다리는 상태 
}
public class FarmController : BuildingEntity
{
    [Header("밭 속성")]
    [SerializeField] private ProgressBarController barObject;
    [SerializeField] private List<CropFieldController> crops;  // 밭 안에서 작물이 심어지는 타일 숫자만큼, 왼쪽위에서 오른쪽 순서로
    [SerializeField] private Transform iconAnchor;



    private List<bool> isPlantedList = new();
    private List<bool> isWateredList = new();
    private List<bool> isHarvestedList = new();
    private List<bool> isWaitingList = new(); // 세이브로드시 작물을 드랍해야할 타일 저장용 

    private float wetTileDuration; // 물 준 타일이 마르는 시간

    public CropData CurrentCropData { private set; get; } // 지금 자라고 있는 작물
    public CropData NextCropData { private set; get; } // 다음에 심을 작물
    private FarmState state = FarmState.None;

    private float wetTimer;
    private bool isTileWet;

    private float growTime;
    private float growTimer;
    private int maxGrowthStage;
    private int currentGrowhStage;
    float timePerStage;

    // 드롭된 아이템을 추적하기 위한 리스트 추가
    private List<DroppedItemController> droppedItems = new();
    private int activePickupTasksCount = 0;

    private FarmIconDisplay farmIconDisplay;

    public void SetNextCrop(CropType type)
    {
        if (type == CropType.nothing)
            NextCropData = null;
        else
            NextCropData = DataManager.Instance.GetCropData(type);

        Debug.Log($"{gameObject.name}: 다음 심을 작물 설정 됨 : {type}");
    }

    public void CompletePlantSeed()
    {
        CurrentCropData = NextCropData;
        if (CurrentCropData == null)
        {
            Debug.LogWarning($"농장건물에 작물 종류를 설정하기 전에 씨앗심기 호출");
        }
        SetCropData();

        foreach (var crop in crops)
        {
            crop.Plant();
        }

        growTimer = 0;
        currentGrowhStage = 0;

        //barObject.SetBar(true);
        state = FarmState.Growing;

        Debug.Log($"{gameObject.name}: 씨앗 심기 완료");

        // 초기 물주기 Task 등록
        foreach (var crop in crops)
        {
            if (crop.isPlanted && !crop.isWatered)
            {
                TaskManager.Instance.AddTask(new Task(TaskType.WaterGround, crop.transform.position, crop.gameObject));
            }
        }
    }

    private void SetCropData()
    {
        if (CurrentCropData == null)
        {
            return;
        }
        foreach (var crop in crops)
        {
            crop.SetCropData(CurrentCropData);
        }

        growTime = CurrentCropData.TimeToGrow;

        //growTime = 10f;
        maxGrowthStage = CurrentCropData.MaxGrowthStage;
        wetTileDuration = (growTime / (CurrentCropData.WateringCount)) + 0.2f; // 오차때문에 0.1초남고 물 더주는거 방지

        timePerStage = growTime / maxGrowthStage;
    }

    protected override void Awake()
    {
        base.Awake();
        barObject.SetBar(false);
    }

    protected override void Start()
    {
        base.Start();
        farmIconDisplay = BuildManager.Instance.GetFarmIconDisplay();
    }

    protected override void Initialize()
    {
        base.Initialize();
        ResetFarm();
    }

    protected override void OnLeftClick(PointerEventData eventData)
    {
        base.OnLeftClick(eventData);

        Debug.Log($"{name} 클릭됨  ");

        // 게임매니저로 이동 
        //if (GameManager.Instance.isCropMode)
        //{
        //    SetNextCrop(GameManager.Instance.CurrentCropData.type);
        //    GameManager.Instance.EndCropMode();
        //}
    }

    private void SetCropIcon()
    {
        if (farmIconDisplay == null)
        {
            return;
        }

        if (NextCropData == CurrentCropData) // 작물 변경예정이 없을떄
            farmIconDisplay.SetIcon(iconAnchor.position, CurrentCropData.Icon);
        else if (NextCropData == null) // 작물이 변경될 예정일때, 다음작물이 없으면(아마 없을것)
        {
            Debug.Log("작물 설정 이상?");
        }
        else
        {
            Debug.Log("3칸 디스플레이");
            farmIconDisplay.SetIcon(iconAnchor.position, CurrentCropData.Icon, NextCropData.Icon);
        }

    }

    protected override void OnPointerEnterEvent()
    {
        base.OnPointerEnterEvent();

        if (state == FarmState.Growing)
        {
            barObject.SetBar(true);
        }
        if (CurrentCropData != null)
        {
            SetCropIcon();
        }
    }

    protected override void OnPointerExitEvent()
    {
        base.OnPointerExitEvent();
        if (barObject.enabled)
            barObject.SetBar(false);
        if (farmIconDisplay != null)
            farmIconDisplay.TurnOffIcon();
    }

    protected override void Update()
    {
        base.Update();

        //테스트용
        //if (Input.GetKeyDown(KeyCode.A))
        //{
        //    Debug.Log("A");
        //    SetNextCrop(CropType.pumpkin);
        //}
        //if (Input.GetKeyDown(KeyCode.B))
        //{
        //    Debug.Log("B");
        //    CompletePlantSeed();
        //}
        //if (Input.GetKeyDown(KeyCode.C))
        //{
        //    Debug.Log("C");
        //    SetFieldsWet();
        //}
        //if (Input.GetKeyDown(KeyCode.D))
        //{
        //    Debug.Log("D");
        //    CompleteHarvest();
        //}

        //if (Input.GetKeyDown(KeyCode.E))
        //{
        //    Debug.Log("E");
        //    SetNextCrop(CropType.nothing);
        //}



        switch (state)
        {
            case FarmState.None: // 대기중, 심을 작물을 선택하면 SetNextCrop을 통해 다음상태로 진행
                if (NextCropData == null) return;
                StartGrowCycle();
                break;
            case FarmState.CropSelected: // 대기중, 캐릭터가 와서 씨앗을 심으면 PlantSeed를 통해 다음상태로 진행
                return;
            case FarmState.Growing: // 작물 성장중, 타일에 물이 마르는지 체크, 성장이 끝나면 
                if (isTileWet) // 타일에 물이 있는동안만 성장
                {
                    wetTimer -= Time.deltaTime;
                    if (wetTimer < 0)
                        SetFieldsDry();

                    growTimer += Time.deltaTime;
                    float growthPercentage = growTimer / growTime;
                    barObject.SetBarScale(growthPercentage);
                    // 성장 단계에 맞춰 작물 스프라이트 변경
                    while (growTimer > (currentGrowhStage + 1) * timePerStage && currentGrowhStage < maxGrowthStage)
                    {
                        Debug.Log($"{gameObject.name}: 농작물 성장 {currentGrowhStage} 단계 => {currentGrowhStage + 1} 단계");
                        currentGrowhStage++;
                        foreach (var crop in crops)
                        {
                            crop.SetSpriteByGrowthStage(currentGrowhStage);
                        }
                    }
                    if (currentGrowhStage >= maxGrowthStage)
                    {
                        barObject.SetBar(false);
                        StartHarvestState();
                    }
                }
                break;
            case FarmState.ReadyToHarvest:
                break;
        }



    }

    private void StartHarvestState()
    {
        Debug.Log($"{gameObject.name}: 성장 완료");
        state = FarmState.ReadyToHarvest;
        SetFieldsDry();

        // 작물 수확 Task 발생 이벤트 트리거
        foreach (var crop in crops)
        {
            if (crop.IsReadyToHarvest())
            {
                TaskManager.Instance.AddTask(new Task(TaskType.Harvest, crop.transform.position, crop.gameObject));
            }
        }
    }

    /// <summary>
    /// 캐릭터가 작물 수확 시 농작물 필드 리셋
    /// </summary>
    public void CompleteHarvest()
    {
        // 농작물 획득 이벤트 트리거
        Debug.Log($"{gameObject.name}: 수확 완료");




        ResetFarm();

    }

    private void StartGrowCycle()
    {
        if (state != FarmState.None) return;

        Debug.Log($"{gameObject.name}: 성장 사이클 시작");
        state = FarmState.CropSelected;
        // 작물 심기 Task 발생 이벤트 트리거

        foreach (var crop in crops)
        {
            if (!crop.isPlanted)
            {
                TaskManager.Instance.AddTask(new Task(TaskType.Plant, crop.transform.position, crop.gameObject));
            }
        }
        //barObject.SetBar(true);
    }

    public void CompleteWatering()
    {
        SetFieldsWet();
    }

    private void SetFieldsWet()
    {

        isTileWet = true;
        wetTimer = wetTileDuration;
        foreach (var crop in crops)
        {
            crop.SetTileWet();
        }
        Debug.Log($"{gameObject.name}: 물주기 완료");
    }

    private void SetFieldsDry()
    {
        isTileWet = false;
        foreach (var crop in crops)
        {
            crop.SetTileDry();
            crop.isWatered = false; // 물이 마를 때 타일 상태도 마른 상태로 초기화
        }
        Debug.Log($"{gameObject.name}: 타일에 물 마름");
        // 물주기 Task 이벤트 발생

        foreach (var crop in crops)
        {
            if (crop.isPlanted && !crop.isWatered && state != FarmState.ReadyToHarvest && CurrentCropData != null)
            {
                TaskManager.Instance.AddTask(new Task(TaskType.WaterGround, crop.transform.position, crop.gameObject));
                // Debug.Log($"[FarmController] 물 마름 → 물주기 Task 추가: {crop.transform.position}");
            }
        }
    }

    /// <summary>
    /// 농장 초기화
    /// </summary>
    public void ResetFarm()
    {
        // 농장 초기화 전 파괴/ 이동 체크
        if (buildingState == BuildingState.DestroyQueued)
        {
            DestroySelf();
            return;
        }
        else if (buildingState == BuildingState.MoveQueued)
        {
            OnReadyToMove();
        }

        state = FarmState.None;
        barObject.SetBar(false);
        foreach (var crop in crops)
        {
            crop.ResetCropField();
        }

        Debug.Log($"{gameObject.name}: 농장 초기화 완료");
    }

    public override object CaptureState()
    {

        var data = new FarmSaveData();
        data.CurrentCropType = CurrentCropData ? CurrentCropData.type : CropType.nothing;
        data.NextCropType = NextCropData ? NextCropData.type : CropType.nothing;
        data.State = state;
        data.IsTileWet = isTileWet;
        data.GrowTimer = growTimer;
        data.WetTimer = wetTimer;

        isPlantedList = new List<bool>(crops.Count);
        isWateredList = new List<bool>(crops.Count);
        isHarvestedList = new List<bool>(crops.Count);
        isWaitingList = new List<bool>(crops.Count);
        for (int i = 0; i < crops.Count; i++)
        {
            isPlantedList.Add(crops[i].isPlanted);
            isWateredList.Add(crops[i].isWatered);
            isHarvestedList.Add(crops[i].isHarvested);
            isWaitingList.Add(crops[i].isWaitingPickup);
        }

        data.IsPlantedList = isPlantedList;
        data.IsWateredList = isWateredList;
        data.IsHarvestedList = isHarvestedList;
        data.IsWatingList = isWaitingList;
        data.commonData = CaptureCommonState();

        return data;
    }

    public override void RestoreState(object state)
    {
        Debug.Log("Farm 데이터 로드 시작");
        var data = (FarmSaveData)state;

        CurrentCropData = DataManager.Instance.GetCropData(data.CurrentCropType);
        NextCropData = DataManager.Instance.GetCropData(data.NextCropType);

        isTileWet = data.IsTileWet;
        growTimer = data.GrowTimer;


        isPlantedList = data.IsPlantedList;
        isWateredList = data.IsWateredList;
        isHarvestedList = data.IsHarvestedList;
        isWaitingList = data.IsWatingList;

        for (int i = 0; i < crops.Count; i++)
        {
            crops[i].isPlanted = isPlantedList[i];
            crops[i].isWatered = isWateredList[i];
            crops[i].isHarvested = isHarvestedList[i];
            crops[i].isWaitingPickup = isWaitingList[i];
        }

        SetCropData();

        switch (data.State)
        {
            case FarmState.None:
                Debug.Log("Farm 데이터 로드 : None");
                break;
            case FarmState.CropSelected:
                Debug.Log("Farm 데이터 로드 : CropSelected");
                foreach (var crop in crops)
                {
                    if (!crop.isPlanted)
                    {
                        TaskManager.Instance.AddTask(new Task(TaskType.Plant, crop.transform.position, crop.gameObject));
                    }
                    else
                        crop.Plant();
                }
                break;
            case FarmState.Growing:
                Debug.Log("Farm 데이터 로드 : Growing");
                RestoreGrowingData();
                break;
            case FarmState.ReadyToHarvest:
                Debug.Log("Farm 데이터 로드 : ReadyToHarvest");
                // 작물 수확 Task 발생 이벤트 트리거
                foreach (var crop in crops)
                {
                    if (crop.IsReadyToHarvest())
                    {
                        crop.SetSpriteByGrowthStage(maxGrowthStage);
                        TaskManager.Instance.AddTask(new Task(TaskType.Harvest, crop.transform.position, crop.gameObject));
                    }
                    else if (crop.isWaitingPickup)
                    {
                        crop.DropCrop();
                    }
                }
                break;
            case FarmState.WaitingPickUp:
                Debug.Log("Farm 데이터 로드 : WaitingPickUp");
                for (int i = 0; i < crops.Count; i++)
                {
                    if (isWaitingList[i])
                        crops[i].DropCrop();
                }
                CreatePickupTasksForDroppedItems();
                break;
        }


        wetTimer = data.WetTimer;
        this.state = data.State;

        RestoreCommonState(data.commonData);
    }

    private void RestoreGrowingData()
    {

        foreach (var crop in crops)
        {
            if (crop.isWatered)
                crop.SetTileWet();
            else
            {
                crop.SetTileDry();
                TaskManager.Instance.AddTask(new Task(TaskType.WaterGround, crop.transform.position, crop.gameObject));
            }
        }

        if(timePerStage <= 0 || growTime <= 0)
        {
            Debug.LogWarning($"농장 데이터 로드중 timePerStage = {timePerStage} 또는 growTime = {growTime} 이상: 로드 스킵");
            return;
        }

        // 작물 성장상태 로드
        currentGrowhStage = (int)(growTimer / timePerStage);

        if (currentGrowhStage == 0)
        {
            foreach (var crop in crops)
            {
                crop.Plant();
            }
        }
        else if (currentGrowhStage <= maxGrowthStage)
        {
            foreach (var crop in crops)
            {
                crop.SetSpriteByGrowthStage(currentGrowhStage);
            }
        }

        //barObject.SetBar(true);
        float growthPercentage = growTimer / growTime;
        barObject.SetBarScale(growthPercentage);
    }

    public List<CropFieldController> GetCrops()
    {
        return crops;
    }

    public void NotifyTilePlanted()
    {
        if (crops.All(crop => crop.isPlanted))
        {
            CompletePlantSeed();
        }
    }

    public void NotifyTileWatered()
    {
        if (crops.All(crop => crop.isWatered))
        {
            CompleteWatering();
        }
    }

    public void NotifyTileHarvested()
    {
        if (crops.All(crop => crop.isHarvested))
        {
            // 모든 수확이 완료된 시점에 드롭된 아이템들을 한 번에 처리
            CreatePickupTasksForDroppedItems();
            state = FarmState.WaitingPickUp;
        }

    }

    /// <summary>
    /// 드롭된 모든 아이템에 대해 Pickup Task를 생성
    /// </summary>
    private void CreatePickupTasksForDroppedItems()
    {
        activePickupTasksCount = droppedItems.Count; // 태스크 수 초기화

        foreach (var item in droppedItems)
        {
            // 드롭된 아이템마다 Pickup Task를 생성하여 TaskManager에 추가
            Task pickupTask = new Task(TaskType.Pickup, item.transform.position, item.gameObject);
            TaskManager.Instance.AddTask(pickupTask);
        }
        droppedItems.Clear(); // 태스크 생성 후 리스트 비우기
    }

    /// <summary>
    /// 아이템이 드롭될 때 호출되어 리스트에 추가
    /// </summary>
    public void AddDroppedItem(DroppedItemController item)
    {
        droppedItems.Add(item);
    }

    // PickupState에서 태스크가 완료될 때마다 호출됩니다.
    public void NotifyPickupTaskComplete()
    {
        activePickupTasksCount--;

        if (activePickupTasksCount <= 0)
        {
            // 모든 픽업 태스크가 완료되면 수확을 최종 완료 처리
            CompleteHarvest();
        }
    }


    public override void DestroySelf()
    {
        base.DestroySelf();
        Destroy(gameObject);
    }

    public override void EnterDestroySequence()
    {
        base.EnterDestroySequence();

        // 막 짓고 아무것도 안한 상태에서는 이동 가능
        if (state == FarmState.None)
            DestroySelf();
    }

    public override void EnterMoveSequence(ConstructionFieldController field)
    {
        base.EnterMoveSequence(field);

        // 막 짓고 아무것도 안한 상태에서는 이동 가능
        if(state == FarmState.None)
            OnReadyToMove();
    }
}
