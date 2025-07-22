using System.Collections.Generic;
using UnityEngine;

/// 캐릭터 자동 행동을 제어하는 FSM 컨트롤러
/// 현재 상태에 따라 움직이며, 우선순위에 따라 작업을 선택해 수행
public class CharacterController : MonoBehaviour
{
    public float moveSpeed = 1.7f;              // 캐릭터 이동 속도
    public float stopDistance = 0.1f;         // 목표 도착 판정 거리
    public Color debugColor = Color.white; // 캐릭터마다 할당할 디버그 색상

    [HideInInspector] public Animator anim;
    [HideInInspector] public Vector2 lastMoveDir = Vector2.down;

    public Queue<Task> taskQueue = new();     // 캐릭터 작업 큐
    public Task currentTask;                  // 현재 수행 중인 작업
    public TaskSelector mySelector;

    public List<TaskType> allowedTaskTypes = new();  // 어떤 작업을 수행할 수 있는지 명시


    // 물 시스템 관련
    public int maxWater = 3;
    public int currentWater = 3;
    public Transform wellTarget;              // 우물 위치 (Inspector 연결)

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

        if (currentState is IdleState && taskQueue.Count == 0)
        {
            Task task = mySelector.GetBestTask(this);

            if (task != null &&
                (task.type == TaskType.WaterGround || task.type == TaskType.FillTrough) &&
                currentWater <= 0)
            {
                Debug.Log($"물이 없어서 {task.type} 스킵");
                return;
            }

            if (task != null)
            {
                // Debug.Log($"캐릭터가 선택한 작업: {task.type} | 위치: {task.targetPosition}");
                task.reservedBy = this;
                task.isAssigned = true;
                EnqueueTask(task);
            }
        }
    }





    /// 상태 전환 메서드 (애니메이션 포함)
    public void ChangeState(IState newState)
    {
        // Debug.Log($"[Character] 상태 전환: {currentState?.GetType().Name} → {newState.GetType().Name}");
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    /// 작업 큐에 작업 추가
    public void EnqueueTask(Task task)
    {
        taskQueue.Enqueue(task);
        //Debug.Log($"[Character] Task 추가: {task.type} @ {task.targetPosition} / 큐 크기: {taskQueue.Count}");
    }

    /// 애니메이션 완료 시 콜백 처리
    public void OnWorkAnimationComplete()
    {
        if (currentState is WateringState ws) ws.OnAnimationComplete();
        else if (currentState is HoeingState hs) hs.OnAnimationComplete();
        else if (currentState is ChoppingState cs) cs.OnAnimationComplete();
    }

    public void CompleteCurrentTaskAndIdle()
    {
        if (currentTask != null)
        {
            TaskManager.Instance.RemoveTask(currentTask);
            currentTask = null;
        }

        ChangeState(new IdleState(this));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (currentTask == null || currentTask.targetObject == null) return;

        if (other.gameObject == currentTask.targetObject)
        {
            Debug.Log($"[도착 감지] {other.name}에 도착!");

            switch (currentTask.type)
            {
                case TaskType.FillTrough:
                    ChangeState(new FillTroughState(this, currentTask.targetPosition));
                    break;
                case TaskType.Chop:
                    ChangeState(new ChoppingState(this, currentTask.targetPosition));
                    break;
                case TaskType.Hoe:
                    ChangeState(new HoeingState(this, currentTask.targetPosition));
                    break;
                case TaskType.WaterGround:
                    ChangeState(new WateringState(this, currentTask.targetPosition));
                    break;
            }
        }
    }

}
