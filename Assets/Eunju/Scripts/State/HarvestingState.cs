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
        character.anim.SetTrigger("Hoe");
        // 수확 로직은 나중에 구현 (작물 정보, 창고 등 필요)
    }

    public void Update()
    {
        if (character.currentTask.targetObject.TryGetComponent(out FarmController farm))
        {
            farm.CompleteHarvest();
        }
        character.CompleteCurrentTaskAndIdle();

    }

    public void Exit() { }
}
