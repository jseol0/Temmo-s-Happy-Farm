using UnityEngine;

/// <summary>
/// 캐릭터가 아무 작업도 없을 때 대기하는 상태
/// 작업 큐가 존재하면 A* 경로 탐색을 시도하고 FollowPathState로 전환
/// </summary>
public class IdleState : IState
{
    private CharacterController character;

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
        if (character.taskQueue.Count == 0) return;

        var nextTask = character.taskQueue.Dequeue();
        character.currentTask = nextTask;

        // 물 부족 시, 우물로 먼저 이동
        if ((nextTask.type == TaskType.WaterGround || nextTask.type == TaskType.FillTrough)
            && character.currentWater <= 0)
        {
            character.taskQueue.Enqueue(nextTask); // 다음 작업 다시 큐에 삽입
            character.ChangeState(new FillWaterState(character));
            return;
        }

        // A* 경로 탐색
        var path = Pathfinding.Instance.FindPath(character.transform.position, nextTask.targetPosition);
        //Debug.Log($"[IdleState] 경로 탐색 요청: from {character.transform.position} to {nextTask.targetPosition}");

        if (path != null && path.Count > 0)
        {
            character.ChangeState(new FollowPathState(character, nextTask, path));
        }
        else
        {
            Debug.LogWarning("경로를 찾을 수 없습니다. 작업을 수행할 수 없음.");
        }
    }

    public void Exit() { }
}
