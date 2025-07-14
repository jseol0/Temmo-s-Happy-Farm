using UnityEngine;

/// 캐릭터가 아무 작업도 없을 때 대기하는 상태.
/// taskQueue가 비어 있지 않으면 다음 작업을 받아 이동을 시작함.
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
        // 큐에 작업이 남아있으면 처리 시작
        if (character.taskQueue.Count > 0)
        {
            var nextTask = character.taskQueue.Dequeue();
            character.currentTask = nextTask;

            // 물이 없으면 우물로 가서 채우기
            if ((nextTask.type == TaskType.WaterGround || nextTask.type == TaskType.FillTrough)
                && character.currentWater <= 0)
            {
                character.taskQueue.Enqueue(nextTask); // 다시 대기열에 추가
                character.ChangeState(new FillWaterState(character));
                return;
            }

            // 이동 상태로 전환
            character.ChangeState(new MovingToTargetState(character, nextTask));
        }
    }

    public void Exit() { }
}
