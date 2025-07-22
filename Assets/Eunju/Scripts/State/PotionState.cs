using UnityEngine;

public class PotionState : IState
{
    CharacterController character;

    public PotionState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Craft");
        // 포션 제작 로직은 추후 구현
    }

    public void Update()
    {
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
