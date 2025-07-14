using System.Linq;
using UnityEngine;

/// 동물 트레이에 물을 채우는 작업 상태
public class FillTroughState : IState
{
    CharacterController character;
    Vector3 targetPosition;
    WaterTrough trough;

    public FillTroughState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");
        trough = FindClosestTrough();  // 위치 기준으로 가장 가까운 트레이 찾기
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
}
