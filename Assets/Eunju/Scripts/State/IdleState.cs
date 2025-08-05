using UnityEngine;

public class IdleState : IState
{
    CharacterController character;

    public IdleState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", false);
    }

    public void Update()
    {
        if (character.taskQueue.Count > 0)
        {
            var nextTask = character.taskQueue.Dequeue();
            Debug.Log($"[IdleState] 작업 발견 → MovingToTarget: {nextTask.type} @ {nextTask.targetPosition}");
            character.ChangeState(new MovingToTargetState(character, nextTask));
        }
    }

    public void Exit() { }
}
