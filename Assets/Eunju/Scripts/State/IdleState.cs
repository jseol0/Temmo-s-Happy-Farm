using UnityEngine;

/// <summary>
/// 캐릭터가 아무 작업도 없을 때 대기하는 상태
/// 작업 큐가 존재하면 A* 경로 탐색을 시도하고 FollowPathState로 전환
/// </summary>
public class IdleState : IState
{
    private CharacterController character;
    private float idleTimer;

    public IdleState(CharacterController character)
    {
        this.character = character;

        // IdleState 진입 시 타이머 초기화
        idleTimer = character.maxIdleTime;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", false);
    }

    public void Update()
    {
        // 1. 작업 큐에 새로운 작업이 있는지 확인
        if (character.taskQueue.Count > 0)
        {
            ProcessTaskQueue();
            return;
        }

        // 2. 작업이 없으면 타이머 감소
        idleTimer -= Time.deltaTime;

        // 3. 타이머가 0 이하가 되면 랜덤 이동 시작
        if (idleTimer <= 0)
        {
            // 랜덤 위치 탐색 및 이동
            MoveToRandomPosition();
            idleTimer = character.maxIdleTime; // 타이머 재설정
        }
    }

    private void ProcessTaskQueue()
    {
        var nextTask = character.taskQueue.Dequeue();


        // 추가: Task의 targetObject가 null인지 검사하여 예외 방지
        if (nextTask.targetObject == null)
        {
            Debug.LogWarning($"[IdleState] 유효하지 않은 작업(TaskType: {nextTask.type})이 발견되어 스킵합니다.");
            return;
        }

        character.currentTask = nextTask;

        // 물 관련 작업이지만 물이 부족한 경우, 우선적으로 우물로 이동
        if ((nextTask.type == TaskType.WaterGround || nextTask.type == TaskType.FillTrough)
        && character.currentWater <= 0)
        {
            // 기존 작업을 다시 큐에 넣고, 물 채우기 상태로 전환
            character.taskQueue.Enqueue(nextTask);
            character.ChangeState(new FillWaterState(character));
            return;
        }

        // 물이 충분하면, 정상적으로 경로를 탐색하여 이동
        if (Pathfinding.Instance != null)
        {
            var path = Pathfinding.Instance.FindPath(character.transform.position, nextTask.targetPosition, character);

            if (path != null && path.Count > 0)
            {
                character.ChangeState(new FollowPathState(character, nextTask, path));
            }
            else
            {
                Debug.LogWarning($"[IdleState] 캐릭터 '{character.gameObject.name}'의 경로를 찾을 수 없습니다. 작업을 수행할 수 없음. 목표: {nextTask.targetPosition}");
                character.ChangeState(new IdleState(character));
            }
        }
        else // Pathfinding 인스턴스가 없을 경우
        {
            Debug.Log("[IdleState] Pathfinding.Instance가 null");
        }
    }

    private void MoveToRandomPosition()
    {
        Vector3 randomPos = Vector3.zero;
        int maxAttempts = 20; // 시도 횟수를 늘려 더 안정적으로 경로를 찾도록 함

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 randomDir = Random.insideUnitCircle * character.randomMoveRadius;
            Vector3 testPos = character.transform.position + new Vector3(randomDir.x, randomDir.y, 0);

            // A*를 통해 유효한 경로가 있는지 직접 검사
            var path = Pathfinding.Instance.FindPath(character.transform.position, testPos);

            if (path != null && path.Count > 0)
            {
                // 유효한 경로를 찾으면 이동 시작
                character.currentTask = null; // 중요: 현재 작업을 null로 설정하여 랜덤 이동임을 표시
                character.ChangeState(new FollowPathState(character, null, path));
                return;
            }
        }

        // Debug.LogWarning($"랜덤 위치 탐색 실패. 최대 {maxAttempts}회 시도 후 경로를 찾을 수 없어 다시 idle상태로 전환");
        character.ChangeState(new IdleState(character));
    }


    public void Exit() { }
}
