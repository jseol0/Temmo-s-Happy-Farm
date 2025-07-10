using UnityEngine;

public class MovingToTargetState : IState
{
    CharacterController character;
    Task task;
    Vector2 animDir;

    public MovingToTargetState(CharacterController character, Task task)
    {
        this.character = character;
        this.task = task;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", true);
        animDir = GetFixedDirection();
        SetAnimation(animDir);
    }

    public void Update()
    {
        if (IsAtTarget())
        {
            character.transform.position = task.targetPosition;
            character.anim.SetBool("IsMoving", false);

            switch (task.type)
            {
                case TaskType.Water:
                    character.ChangeState(new WateringState(character, task.targetPosition));
                    break;
                case TaskType.Hoe:
                    character.ChangeState(new HoeingState(character, task.targetPosition));
                    break;
                case TaskType.Chop:
                    character.ChangeState(new ChoppingState(character, task.targetPosition));
                    break;
            }

            return;
        }

        MoveTowardsTarget();
    }

    public void Exit() { }

    Vector2 GetFixedDirection()
    {
        Vector2 dir = (task.targetPosition - (Vector2)character.transform.position).normalized;
        return Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
            ? new Vector2(Mathf.Sign(dir.x), 0)
            : new Vector2(0, Mathf.Sign(dir.y));
    }

    void SetAnimation(Vector2 dir)
    {
        character.lastMoveDir = dir;
        character.anim.SetFloat("MoveX", dir.x);
        character.anim.SetFloat("MoveY", dir.y);
    }

    bool IsAtTarget()
    {
        return ((Vector2)character.transform.position - task.targetPosition).sqrMagnitude <= character.stopDistance * character.stopDistance;
    }

    void MoveTowardsTarget()
    {
        Vector2 dir = (task.targetPosition - (Vector2)character.transform.position).normalized;
        character.transform.position += (Vector3)dir * character.moveSpeed * Time.deltaTime;

        character.anim.SetFloat("MoveX", animDir.x);
        character.anim.SetFloat("MoveY", animDir.y);
    }
}
