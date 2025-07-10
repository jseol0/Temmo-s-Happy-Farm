using UnityEngine;

public class ChoppingState : IState
{
    CharacterController character;
    bool animationDone = false;

    public ChoppingState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Chop");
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

