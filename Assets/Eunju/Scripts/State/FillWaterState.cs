using UnityEngine;

/// 캐릭터가 우물에 가서 물을 채우는 FSM 상태
public class FillWaterState : IState
{
    CharacterController character;
    bool animationDone = false;

    public FillWaterState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        Debug.Log("[FillWaterState] Enter 호출됨");

        character.anim.SetTrigger("Water");
    }

    public void Update()
    {
        if (!animationDone) return;

        character.currentWater = character.maxWater;
        Debug.Log("[FillWaterState] 물 채움 완료 → Idle");

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
