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
        character.anim.SetTrigger("Water");
    }

    public void Update()
    {
        if (!animationDone) return;

        character.currentWater = character.maxWater;
        // Debug.Log("[FillWaterState] 물 채움 완료 → Idle");

        //물채우기 끝났음을 알리는 이벤트 트리거
        EventManager.Trigger(new TaskCompletedWellOrStorage(character));

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
