using UnityEngine;

/// 타일에 물을 주는 상태. 애니메이션이 끝나면 물을 주고 물량 차감.
public class WateringState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;

    public WateringState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");
    }

    public void Update()
    {
        if (!animationDone) return;

        if (character.currentTask.targetObject.TryGetComponent(out CropFieldController cropTile))
        {
            cropTile.NotifyWateredToFarm();  // 타일 상태 변경 & FarmController에게 알림
        }

        character.currentWater--;

        // 물이 다 떨어졌으면 우물로 이동, 아니면 Idle
        if (character.currentWater <= 0)
        {
            character.CompleteCurrentTaskAndIdle();
            character.ChangeState(new FillWaterState(character));
        }
        else
        {
            character.CompleteCurrentTaskAndIdle();
        }

    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
