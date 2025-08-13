using UnityEngine;


public class FillTroughState : IState
{
    CharacterController character;

    private CowWaterTroughController trough;

    public FillTroughState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");

        character.StartCoroutine(FillTroughRoutine());
    }

    public void Update() { }

    public void Exit() { }

    private System.Collections.IEnumerator FillTroughRoutine()
    {
        yield return new WaitForSeconds(1f);

        if (character.currentTask.targetObject != null &&
            character.currentTask.targetObject.TryGetComponent(out CowWaterTroughController foundTrough))
        {
            trough = foundTrough;
        }

        if (trough != null)
        {
            trough.Water();
        }

        character.CompleteCurrentTaskAndIdle();
    }
}

