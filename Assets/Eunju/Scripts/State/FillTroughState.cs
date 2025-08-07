using UnityEngine;


public class FillTroughState : IState
{
    CharacterController character;
    bool animationDone = false;
    WaterTrough trough;

    public FillTroughState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");

        // 트레이 확인
        if (character.currentTask.targetObject != null &&
            character.currentTask.targetObject.TryGetComponent(out WaterTrough foundTrough))
        {
            trough = foundTrough;
        }

        /// 정면 애니메이션 방향 설정
        if (character.currentTask.targetObject != null)
        {
            Vector2 dir = ((Vector2)character.currentTask.targetObject.transform.position - (Vector2)character.transform.position).normalized;
            Vector2 simpleDir = character.SimplifyDirection(dir);

            character.anim.SetFloat("MoveX", simpleDir.x);
            character.anim.SetFloat("MoveY", simpleDir.y);
            character.lastMoveDir = simpleDir;
        }
    }

    public void Update()
    {
        if (!animationDone) return;

        if (trough != null)
        {
            trough.Refill();
        }

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
