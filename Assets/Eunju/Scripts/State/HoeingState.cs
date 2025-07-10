using UnityEngine;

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

        Debug.Log($"[HoeingState] {cellPos}에 밭을 갈아 Dry로 만들었습니다.");

        character.ChangeState(new IdleState(character));
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}

