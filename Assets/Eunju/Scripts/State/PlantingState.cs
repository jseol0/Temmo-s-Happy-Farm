using System.Collections.Generic;
using UnityEngine;

/// 밭에 씨앗을 심는 상태
public class PlantingState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;

    

    public PlantingState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Hoe"); // 기존 애니메이션 그대로 사용
    }

    public void Update()
    {
        if (!animationDone) return;

        Vector3Int cellPos = FarmManager.Instance.tilemap.WorldToCell(targetPosition);

        // 타일을 "심은 상태"로 처리
        if (character.currentTask.targetObject.TryGetComponent(out CropFieldController cropTile))
        {
            cropTile.NotifyPlantedToFarm();  // 타일 상태 변경 & FarmController에게 알림
        }

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
