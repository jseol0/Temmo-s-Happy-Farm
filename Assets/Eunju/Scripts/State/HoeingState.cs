using UnityEngine;

public class HoeingState : IState
{
    CharacterController character;
    bool animationDone = false;

    public HoeingState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Hoe");
    }

    public void Update()
    {
        if (!animationDone) return;

        character.ChangeState(new IdleState(character));
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}

