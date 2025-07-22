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

        // 타일을 "심은 상태"로 처리 (아직 정확한 정보 없음 → 심플 구현)
        FarmManager.Instance.tileStates[cellPos] = TileState.Dry;
        Debug.Log($"[PlantingState] {cellPos} 위치에 씨앗 심음");

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
