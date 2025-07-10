using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float stopDistance = 0.1f;

    [HideInInspector] public Animator anim;
    [HideInInspector] public Vector2 lastMoveDir = Vector2.down;

    public Queue<Task> taskQueue = new Queue<Task>();

    private IState currentState;

    void Start()
    {
        anim = GetComponent<Animator>();
        ChangeState(new IdleState(this));
    }

    void Update()
    {
        currentState?.Update();
    }

    public void ChangeState(IState newState)
    {
        Debug.Log($"[Character] 상태 전환: {currentState?.GetType().Name} → {newState.GetType().Name}");
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void EnqueueTask(Task task)
    {
        taskQueue.Enqueue(task);
        Debug.Log($"[Character] Task 추가: {task.type} @ {task.targetPosition} / 큐 크기: {taskQueue.Count}");
    }

    public void OnWorkAnimationComplete()
    {
        if (currentState is WateringState ws) ws.OnAnimationComplete();
        else if (currentState is HoeingState hs) hs.OnAnimationComplete();
        else if (currentState is ChoppingState cs) cs.OnAnimationComplete();
    }
}
