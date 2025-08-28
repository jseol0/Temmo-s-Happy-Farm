using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A*로 생성된 경로(path)를 따라 이동하는 상태
/// 경로를 모두 따라가면 작업(Task)에 맞는 상태로 전환됨
/// </summary>
public class FollowPathState : IState
{
    private CharacterController character;
    private Task task;
    private List<Vector3> path;
    private int currentIndex = 0;

    public FollowPathState(CharacterController character, Task task, List<Vector3> path)
    {
        this.character = character;
        this.task = task;
        this.path = path;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", true);
        currentIndex = 0;

        // 첫 이동 방향 기준 애니메이션 방향 설정
        SetAnimation(GetMoveDirection());
    }

    public void Update()
    {
        if (path == null || currentIndex >= path.Count)
        {
            CompletePath();
            return;
        }

        Vector3 target = path[currentIndex];
        float dist = Vector3.Distance(character.transform.position, target);

        if (dist < 0.05f)
        {
            // 경유지 도달 → 다음 경유지로
            currentIndex++;
        }
        else
        {
            // 현재 위치 → 다음 경유지로 이동
            Vector3 dir = (target - character.transform.position).normalized;
            character.transform.position += dir * character.moveSpeed * Time.deltaTime;

            // 매 프레임 이동 방향에 따라 애니메이션 갱신
            SetAnimation(new Vector2(dir.x, dir.y));
        }
    }

    public void Exit()
    {
        character.anim.SetBool("IsMoving", false);
    }

    /// <summary>
    /// 경로 끝에 도달했을 때 실행:
    /// - 작업 오브젝트 방향 기준으로 캐릭터 방향 조정
    /// - 작업 종류에 맞는 상태로 전환
    /// </summary>
    void CompletePath()
    {
        character.anim.SetBool("IsMoving", false);

        // 1. 랜덤 이동인 경우
        if (this.task == null)
        {
            //Debug.Log("[FollowPathState] 작업 없음. Idle 상태로 전환.");
            character.ChangeState(new IdleState(character));
            return;
        }

        // 2. 일반 작업인 경우
        Vector3 toTarget = (task.targetObject != null)
            ? task.targetObject.transform.position - character.transform.position
            : (Vector3)(task.originalTargetPosition - (Vector2)character.transform.position);

        SetAnimation(new Vector2(toTarget.x, toTarget.y));

        switch (task.type)
        {
            case TaskType.WaterGround:
                character.ChangeState(new WateringState(character, task.targetPosition));
                break;
            case TaskType.FillTrough:
                character.ChangeState(new FillTroughState(character, task.targetPosition));
                break;
            case TaskType.FillWater:
                character.ChangeState(new FillWaterState(character));
                break;
            case TaskType.Plant:
                character.ChangeState(new PlantingState(character, task.targetPosition));
                break;
            case TaskType.Harvest:
                character.ChangeState(new HarvestingState(character, task.targetPosition));
                break;
            case TaskType.Chop:
                character.ChangeState(new ChoppingState(character, task.targetPosition));
                break;
            case TaskType.Pickup:
                character.ChangeState(new PickupState(character));
                break;
            case TaskType.Storage:
                character.ChangeState(new StorageState(character));
                break;
            // 만약 정의되지 않은 TaskType이 들어오면 Idle로 돌아감
            default:
                character.ChangeState(new IdleState(character));
                break;
        }

    }

    /// <summary>
    /// 시작 위치와 다음 경유지 기준으로 초기 이동 방향 계산
    /// </summary>
    Vector2 GetMoveDirection()
    {
        if (path.Count < 2) return Vector2.down;
        return (path[1] - path[0]).normalized;
    }

    /// <summary>
    /// 캐릭터의 애니메이션 방향 설정 (4방향 기준)
    /// </summary>
    void SetAnimation(Vector2 dir)
    {
        Vector2 simpleDir = SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;
    }

    /// <summary>
    /// 방향 벡터를 4방향(상하좌우)으로 정리
    /// - 대각선이 아닌 가장 뚜렷한 축 방향만 유지
    /// </summary>
    Vector2 SimplifyDirection(Vector2 dir)
    {
        dir.Normalize();
        return Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
            ? new Vector2(Mathf.Sign(dir.x), 0)  // 좌우 우선
            : new Vector2(0, Mathf.Sign(dir.y)); // 상하 우선
    }
}
