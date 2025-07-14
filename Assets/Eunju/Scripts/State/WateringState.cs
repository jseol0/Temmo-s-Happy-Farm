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

        // 정확한 타일 위치를 구해 타일 상태 변경
        Vector3Int cellPos = FarmManager.Instance.tilemap.WorldToCell(targetPosition);
        Vector3 cellCenter = FarmManager.Instance.tilemap.GetCellCenterWorld(cellPos);
        FarmManager.Instance.SetTileWet(cellCenter);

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
