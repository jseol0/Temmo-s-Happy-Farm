using UnityEngine;


public class FillTroughState : IState
{
    CharacterController character;

    private CowWaterTroughController trough;

    public FillTroughState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");

        // 코루틴을 시작하여 물주는 애니메이션과 로직을 순차적으로 처리
        character.StartCoroutine(FillTroughRoutine());
    }

    public void Update() { }

    public void Exit() { }

    // 물주는 로직을 코루틴으로 구현
    private System.Collections.IEnumerator FillTroughRoutine()
    {
        // 1. 물주는 애니메이션 시간만큼 대기 (예: 1초)
        // 이 시간은 실제 애니메이션 클립 길이에 맞게 조정하세요.
        yield return new WaitForSeconds(1f);

        // 2. 캐릭터의 현재 작업(Task)에서 물통 오브젝트 찾기
        if (character.currentTask.targetObject != null &&
            character.currentTask.targetObject.TryGetComponent(out CowWaterTroughController foundTrough))
        {
            trough = foundTrough;
        }

        // 3. 물통에 물 채우기
        if (trough != null)
        {
            trough.Water();
        }

        // 4. 모든 작업이 완료되었음을 알리고 Idle 상태로 복귀
        character.CompleteCurrentTaskAndIdle();
    }
}

