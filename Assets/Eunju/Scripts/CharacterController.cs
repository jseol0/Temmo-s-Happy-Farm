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
public class CharacterController : MonoBehaviour
{
    // 캐릭터 기본 설정
    [Header("캐릭터 기본 설정")]
    public float moveSpeed = 1.6f;                   // 캐릭터 이동 속도
    public float stopDistance = 0.1f;                // 목표 도착 판정 거리
    public Color debugColor = Color.white;           // 캐릭터마다 할당할 디버그 색상
    [HideInInspector] public Animator anim;
    [HideInInspector] public Vector2 lastMoveDir = Vector2.down;

    // 작업 설정
    [Header("작업 설정")]
    public CharacterRole role = CharacterRole.Main;  // 캐릭터 역할 (기본값은 Main)
    public TaskSelector mySelector;
    public List<TaskType> allowedTaskTypes = new();  // 어떤 작업을 수행할 수 있는지 명시
    public Queue<Task> taskQueue = new();            // 캐릭터 작업 큐
    public Task currentTask;                         // 현재 수행 중인 작업

    // 자원 및 위치
    [Header("자원 및 위치")]
    // 물 시스템 관련
    public int maxWater = 3;
    public int currentWater = 3;
    public Transform wellTarget;    // 우물 위치
    public Transform storagePoint;  // 창고 위치

    // 행동 횟수 기록 변수들
    [Header("행동 횟수 기록")]
    [SerializeField] private int waterCount;
    [SerializeField] private int harvestCount;
    [SerializeField] private int plantCount;
    [SerializeField] private int chopCount;

    // idle 상태 설정
    [Header("idle 상태 설정")]
    [Range(0, 5)] public float maxIdleTime = 3f;     // 랜덤 이동 전 대기 시간
    public float randomMoveRadius = 5f;              // 랜덤 이동 범위

    // 외부에서 읽기만 가능한 public 속성으로 유지
    public int WaterCount => waterCount;
    public int HarvestCount => harvestCount;
    public int PlantCount => plantCount;
    public int ChopCount => chopCount;

    private IState currentState;

    void Start()
    {
        anim = GetComponent<Animator>();
        mySelector = GetComponent<TaskSelector>();
        ChangeState(new IdleState(this));
    }

    void Update()
    {
        currentState?.Update();

        // Idle 상태이고 작업이 없을 때 → 작업 선택
        if (currentState is IdleState && taskQueue.Count == 0)
        {
            Task task = SelectNextTask();

            // 물 관련 작업인데 물이 없으면 스킵
            if (task != null &&
                (task.type == TaskType.WaterGround || task.type == TaskType.FillTrough) &&
                currentWater <= 0)
            {
                Debug.Log($"물이 없어서 {task.type} 스킵");
                return;
            }

            // 작업 예약
            if (task != null)
            {
                task.reservedBy = this;
                task.isAssigned = true;
                EnqueueTask(task);
            }
        }
    }

    /// 캐릭터 역할에 따라 적절한 작업을 선택
    private Task SelectNextTask()
    {
        if (role == CharacterRole.Main && mySelector != null)
        {
            // 우선순위 + 거리 기반
            return mySelector.GetBestTask(this);
        }

        if (role == CharacterRole.Worker && allowedTaskTypes.Count > 0)
        {
            // Worker는 첫 번째 TaskType만 처리
            TaskType type = allowedTaskTypes[0];
            return TaskManager.Instance.allTasks
                .FirstOrDefault(t => !t.IsReservedOrAssigned() && t.type == type);
        }

        return null;
    }

    /// FSM 상태 전환
    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    /// 작업 큐에 작업 추가
    public void EnqueueTask(Task task)
    {
        taskQueue.Enqueue(task);
    }

    /// 애니메이션 완료 콜백 처리
    public void OnWorkAnimationComplete()
    {
        if (currentState is WateringState ws) ws.OnAnimationComplete();
        else if (currentState is PlantingState ps) ps.OnAnimationComplete();
        else if (currentState is ChoppingState cs) cs.OnAnimationComplete();
        else if (currentState is HarvestingState hs) hs.OnAnimationComplete();
        else if (currentState is FillWaterState fw) fw.OnAnimationComplete();
        else if (currentState is FillTroughState ft) ft.OnAnimationComplete();
    }

    /// 현재 작업 완료 후 Idle로 복귀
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

    // 행동 횟수를 증가시키는 메서드
    public void IncrementWaterCount() { waterCount++; }
    public void IncrementHarvestCount() { harvestCount++; }
    public void IncrementPlantCount() { plantCount++; }
    public void IncrementChopCount() { chopCount++; }

}
