using UnityEngine;

/// 목표 위치까지 이동하고 도달하면 작업 상태로 전환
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
            // 셀 중심으로 정확히 이동시킴
            Vector3Int cellPos = FarmManager.Instance.tilemap.WorldToCell(task.targetPosition);
            Vector3 center = FarmManager.Instance.tilemap.GetCellCenterWorld(cellPos);
            character.transform.position = center;

            character.anim.SetBool("IsMoving", false);

            // 작업 종류에 따라 상태 전환
            switch (task.type)
            {
                case TaskType.WaterGround:
                    character.ChangeState(new WateringState(character, task.targetPosition));
                    break;
                case TaskType.Hoe:
                    character.ChangeState(new HoeingState(character, task.targetPosition));
                    break;
                case TaskType.Chop:
                    character.ChangeState(new ChoppingState(character, task.targetPosition));
                    break;
                case TaskType.FillTrough:
                    character.ChangeState(new FillTroughState(character, task.targetPosition));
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

    /// 셀 좌표 기준으로 도달 여부를 판정 (정확도 개선)
    bool IsAtTarget()
    {
        Vector3Int currentCell = FarmManager.Instance.tilemap.WorldToCell(character.transform.position);
        Vector3Int targetCell = FarmManager.Instance.tilemap.WorldToCell(task.targetPosition);
        return currentCell == targetCell;
    }

    void MoveTowardsTarget()
    {
        Vector2 dir = (task.targetPosition - (Vector2)character.transform.position).normalized;
        character.transform.position += (Vector3)dir * character.moveSpeed * Time.deltaTime;

        character.anim.SetFloat("MoveX", animDir.x);
        character.anim.SetFloat("MoveY", animDir.y);
    }
}
