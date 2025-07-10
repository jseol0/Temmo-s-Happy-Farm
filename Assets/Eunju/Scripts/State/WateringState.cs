using UnityEngine;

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

        FarmManager.Instance.SetTileWet(targetPosition);
        character.ChangeState(new IdleState(character));
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
