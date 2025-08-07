using System.Linq;
using UnityEngine;

/// 동물 트레이에 물을 채우는 작업 상태
public class FillTroughState : IState
{
    CharacterController character;
    Vector3 targetPosition;
    WaterTrough trough;

    bool animationDone = false;

    public FillTroughState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");
        trough = FindClosestTrough();  // 위치 기준으로 가장 가까운 트레이 찾기

        // 타겟 오브젝트 방향을 바라보게 정렬
        Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
        Vector2 simpleDir = character.SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;
    }

    public void Update()
    {
        if (trough != null)
        {
            trough.Refill();
        }

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    /// 위치 기준으로 가장 가까운 트레이 탐색
    WaterTrough FindClosestTrough()
    {
        return Object.FindObjectsByType<WaterTrough>(FindObjectsSortMode.None)
            .OrderBy(t => Vector3.Distance(t.transform.position, targetPosition))
            .FirstOrDefault();
    }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
