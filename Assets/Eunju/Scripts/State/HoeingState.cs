using UnityEngine;

/// 괭이질 작업 처리 상태
/// 타일을 Dry 상태로 만들어 농작 가능 상태로 전환
public class HoeingState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;

    public HoeingState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Hoe");
    }

    public void Update()
    {
        if (!animationDone) return;

        Vector3Int cellPos = FarmManager.Instance.tilemap.WorldToCell(targetPosition);
        FarmManager.Instance.tilemap.SetTile(cellPos, FarmManager.Instance.dryTile);
        FarmManager.Instance.tileStates[cellPos] = TileState.Dry;

        Debug.Log($"[HoeingState] {cellPos} 위치를 Dry로 설정");

        // 작업 완료 처리
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
