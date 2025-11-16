using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// 캐릭터 역할 구분
public enum CharacterRole
{
    Main,    // 여러 작업 수행, 우선순위 기반
    Worker   // 단일 작업만 수행
}

/// 캐릭터 자동 행동을 제어하는 FSM 컨트롤러
/// 현재 상태에 따라 움직이며, 우선순위에 따라 작업을 선택해 수행
public class CharacterController : MonoBehaviour, ISaveable
{
    [Header("캐릭터 ID")]
    [Tooltip("세이브 데이터와 매칭될 이 캐릭터의 고유 ID.")]
    public string characterID;

    private CharacterData initialData;

    // 캐릭터 기본 설정
    [Header("캐릭터 기본 설정")]
    public string name = "티모";
    public Transform startingPoint;                  // main 캐릭터 시작 위치
    public float moveSpeed = 1.6f;                   // 캐릭터 이동 속도
    public float stopDistance = 0.1f;                // 목표 도착 판정 거리
    public Color debugColor = Color.white;           // 캐릭터마다 할당할 디버그 색상
    [HideInInspector] public Animator anim;
    [HideInInspector] public Vector2 lastMoveDir = Vector2.down;

    // 물 시스템 관련
    [Header("캐릭터 물통")]
    public int maxWater = 3;
    public int currentWater = 3;

    // 업그레이드 레벨 변수
    [Header("업그레이드 레벨")]
    public int speedLevel = 1;
    public int waterLevel = 1;
    public int carryLevel = 1;

    // 작업 설정
    [Header("작업 설정")]
    public CharacterRole role = CharacterRole.Main;  // 캐릭터 역할 (기본값은 Main)
    public bool canUseWater = false;
    public TaskSelector mySelector;
    public List<TaskType> allowedTaskTypes = new();  // 어떤 작업을 수행할 수 있는지 명시
    public Queue<Task> taskQueue = new();            // 캐릭터 작업 큐
    public Task currentTask;                         // 현재 수행 중인 작업


    // 아이템 운반
    [Header("아이템 운반")]
    public int maxCarryCount = 1;   // 운반 가능한 기본 개수
    public List<ItemData> carriedItems = new List<ItemData>();
    public List<DroppedItemController> droppedItems = new List<DroppedItemController>();
    [SerializeField] private ItemBubbleController itembubble;
    public ItemBubbleController ItemBubble => itembubble;

    // idle 상태 설정
    [Header("idle 상태 설정")]
    [Range(0, 5)] public float maxIdleTime = 3f;     // 랜덤 이동 전 대기 시간
    public float randomMoveRadius = 5f;              // 랜덤 이동 범위

    private IState currentState;
    private float taskFindCooldown = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        mySelector = GetComponent<TaskSelector>();
        ChangeState(new IdleState(this));

        initialData = new CharacterData
        {
            characterID = this.characterID,
            characterName = this.name,
            moveSpeed = this.moveSpeed,
            maxCarryCount = this.maxCarryCount,
            maxWater = this.maxWater,
            speedLevel = this.speedLevel,
            waterLevel = this.waterLevel,
            carryLevel = this.carryLevel
        };
    }

    void Update()
    {

        //Debug.Log($"현재 캐릭터 [{characterID}]의 실제 이름: {this.name}");
        currentState?.Update();

        if (taskFindCooldown > 0f)
        {
            taskFindCooldown -= Time.deltaTime;
        }

        // Idle 상태이고 작업이 없을 때 → 작업 선택
        if (currentState is IdleState && taskQueue.Count == 0)
        {
            Task task = SelectNextTask();
            
            // 작업 예약
            if (task != null)
            {
                task.reservedBy = this;
                task.isAssigned = true;
                EnqueueTask(task);
            }
            else
            {
                // 작업 찾기 실패 (갇힌 캐릭터 또는 할 일 없음)
                // 1초 동안 작업 탐색을 멈추기(낭비 방지)
                taskFindCooldown = 1.0f;
            }
        }
    }

    /// 캐릭터 역할에 따라 적절한 작업을 선택
    private Task SelectNextTask()
    {
        // 아이템 운반 중일 때의 판단 로직
        if (carriedItems.Count > 0)
        {
            bool isFull = carriedItems.Count >= maxCarryCount;

            // 가장 가까운 픽업 Task를 찾기 (거리가 가까운 순서대로 정렬)
            Task closestPickupTask = TaskManager.Instance.allTasks
                .Where(t => t.type == TaskType.Pickup && !t.IsReservedOrAssigned())
                .OrderBy(t => Vector3.Distance(transform.position, t.targetPosition))
                .FirstOrDefault();

            // 조건 1: 가방이 덜 찼고, 주울 아이템도 남아있는가? -> 그럼 더 주우러 간다.
            if (!isFull && closestPickupTask != null)
            {
                return closestPickupTask;
            }

            // 조건 2: 가방이 꽉 찼거나, 더 이상 주울 아이템이 없는가? -> 그럼 저장고로 간다.
            Transform closestStorage = LocationManager.Instance.GetClosestStorage(transform.position);
            if (closestStorage != null)
            {
                return new Task(TaskType.Storage, closestStorage.position, closestStorage.gameObject);
            }
            else
            {
                // 저장고를 못 찾으면, 대기
                return null;
            }
        }

        if (role == CharacterRole.Main && mySelector != null)
        {
            // 우선순위 + 거리 기반
            return mySelector.GetBestTask(this);
        }

        if (role == CharacterRole.Worker && allowedTaskTypes.Count > 0)
        {
            // Worker는 allowedTaskTypes 리스트 순서대로 태스크를 찾기(우선순위)
            foreach (TaskType allowedType in allowedTaskTypes)
            {
                // 물이 없으면 다음 작업으로
                if ((allowedType == TaskType.WaterGround || allowedType == TaskType.FillTrough) && currentWater <= 0)
                {
                    continue;
                }

                var tasksOfType = TaskManager.Instance.allTasks
                    .Where(t => !t.IsReservedOrAssigned() && t.type == allowedType)
                    .OrderBy(t => Vector3.Distance(transform.position, t.targetPosition));

                if (!tasksOfType.Any())
                {
                    continue; // 이 타입의 작업이 없으면 다음 타입 검사
                }

                // 경로 찾기
                foreach (var task in tasksOfType)
                {
                    var path = Pathfinding.Instance.FindPath(transform.position, task.targetPosition, this);
                    
                    if (path != null && path.Count > 0)
                    {
                        // 경로가 작업 반환
                        return task;
                    }
                }
                // (이 타입의 모든 작업 후보를 검사했지만, 경로가 있는 작업이 하나도 없었음)
            }
        }

        return null;
    }

    // FSM 상태 전환
    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    // 작업 큐에 작업 추가
    public void EnqueueTask(Task task)
    {
        taskQueue.Enqueue(task);
    }

    // 애니메이션 완료 콜백 처리
    public void OnWorkAnimationComplete()
    {
        if (currentState is WateringState ws) ws.OnAnimationComplete();
        else if (currentState is PlantingState ps) ps.OnAnimationComplete();
        else if (currentState is ChoppingState cs) cs.OnAnimationComplete();
        else if (currentState is HarvestingState hs) hs.OnAnimationComplete();
        else if (currentState is FillWaterState fw) fw.OnAnimationComplete();
    }

    // 현재 작업 완료 후 Idle로 복귀
    public void CompleteCurrentTaskAndIdle()
    {
        if (currentTask != null)
        {
            TaskManager.Instance.RemoveTask(currentTask);
            currentTask = null;
        }

        ChangeState(new IdleState(this));
    }

    public Vector2 SimplifyDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return new Vector2(Mathf.Sign(dir.x), 0);  // 좌/우 우선
        }
        else
        {
            return new Vector2(0, Mathf.Sign(dir.y));  // 상/하 우선
        }
    }

    // 행동 횟수 증가
    public void IncrementPlantCount()
    {
        string achievementName = "씨앗을 50번 심기";
        if (!AchievementManager.Instance.IsAchievementCompleted(achievementName))
        {
            AchievementManager.Instance.AddAction(achievementName);
        }
    }
    public void IncrementWaterCount() 
    {
        string achievementName = "밭에 물 50번 주기";
        if (!AchievementManager.Instance.IsAchievementCompleted(achievementName))
        {
            AchievementManager.Instance.AddAction(achievementName);
        }
    }
    public void IncrementHarvestCount()
    {
        string achievementName = "수확을 50번 하기";
        if (!AchievementManager.Instance.IsAchievementCompleted(achievementName))
        {
            AchievementManager.Instance.AddAction(achievementName);
        }
    }
    public void IncrementChopCount()
    {
        string achievementName = "벌목을 50번 하기";
        if (!AchievementManager.Instance.IsAchievementCompleted(achievementName))
        {
            AchievementManager.Instance.AddAction(achievementName);
        }
    }

    // 캐릭터 모든 상태 리셋
    public void ResetCharacterState()
    {
        taskQueue.Clear();
        currentTask = null;

        carriedItems.Clear();
        droppedItems.Clear();

        if (itembubble != null)
        {
            itembubble.HideItemIcon();
        }

        if (initialData != null)
        {
            this.name = initialData.characterName;
            this.moveSpeed = initialData.moveSpeed;
            this.maxCarryCount = initialData.maxCarryCount;
            this.maxWater = initialData.maxWater;
            this.speedLevel = initialData.speedLevel;
            this.waterLevel = initialData.waterLevel;
            this.carryLevel = initialData.carryLevel;
        }

        if (mySelector != null)
        {
            mySelector.InitializeMappings();
        }

        currentWater = maxWater;

        ChangeState(new IdleState(this));

        transform.position = startingPoint.position;

        Debug.Log(gameObject.name + " 캐릭터의 상태와 스탯이 초기화되었습니다.");
    }

    // 물통 최대치를 업그레이드
    public void UpgradeMaxWater(int amount)
    {
        maxWater += amount;
        waterLevel++;
        Debug.Log($"{gameObject.name}의 물통 크기가 {maxWater}로 업그레이드되었습니다.");
        // 참고: 현재 물 양도 함께 채워줄지 여부는 기획에 따라 결정
        // currentWater = maxWater;
    }

    // 이동 속도를 업그레이드
    public void UpgradeMoveSpeed(float amount)
    {
        moveSpeed += amount;
        speedLevel++;
        Debug.Log($"{gameObject.name}의 이동 속도가 {moveSpeed}로 업그레이드되었습니다.");
    }

    // 운반 개수 업그레이드
    public void UpgradeCarryCount(int amount)
    {
        maxCarryCount += amount;
        carryLevel++;
        Debug.Log($"{gameObject.name}의 운반 가능 개수가 {maxCarryCount}로 업그레이드되었습니다.");
    }

    public string GetUniqueID()
    {
        return characterID;
    }

    public object CaptureState()
    {
        // 현재 캐릭터의 스탯을 CharacterData 객체에 담아서 반환
        var data = new CharacterData
        {
            characterID = this.characterID,
            characterName = this.name,
            moveSpeed = this.moveSpeed,
            maxCarryCount = this.maxCarryCount,
            maxWater = this.maxWater,
            speedLevel = this.speedLevel,
            waterLevel = this.waterLevel,
            carryLevel = this.carryLevel,
            taskPriorities = new List<TaskPriorityData>()
        };

        if (role == CharacterRole.Main && mySelector != null)
        {
            foreach (var entry in mySelector.taskGroupPriorities)
            {
                data.taskPriorities.Add(new TaskPriorityData { group = entry.Key, priority = entry.Value });
            }
        }

        return data;
    }

    public void RestoreState(object state)
    {
        // 로드된 데이터를 CharacterData로 변환
        var saveData = state as CharacterData;
        if (saveData == null) return;

        // 저장된 값으로 현재 캐릭터의 스탯을 덮어쓰기
        this.name = saveData.characterName;
        this.moveSpeed = saveData.moveSpeed;
        this.maxCarryCount = saveData.maxCarryCount;
        this.maxWater = saveData.maxWater;
        this.speedLevel = saveData.speedLevel;
        this.waterLevel = saveData.waterLevel;
        this.carryLevel = saveData.carryLevel;

        if (role == CharacterRole.Main && mySelector != null && saveData.taskPriorities != null && saveData.taskPriorities.Count > 0)
        {
            mySelector.taskGroupPriorities.Clear();
            foreach (var priorityData in saveData.taskPriorities)
            {
                mySelector.taskGroupPriorities[priorityData.group] = priorityData.priority;
            }
            Debug.Log($"[{characterID}] 캐릭터 우선순위 복원 완료.");
        }

        Debug.Log($"[{characterID}] 캐릭터 데이터 복원 완료. 속도: {moveSpeed} 운반개수: {maxCarryCount} 물통크기: {maxWater}");
    }

}
