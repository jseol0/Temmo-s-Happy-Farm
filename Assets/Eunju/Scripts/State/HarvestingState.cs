using UnityEngine;

public class HarvestingState : IState
{
    CharacterController character;
    Vector3 targetPosition;

    public HarvestingState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Harvest");
        // 수확 로직은 나중에 구현 (작물 정보, 창고 등 필요)
    }

    public void Update()
    {
        // 스텁 단계
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
