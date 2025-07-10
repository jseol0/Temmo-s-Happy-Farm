using UnityEngine;

public class ChoppingState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;

    public ChoppingState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Chop");
    }

    public void Update()
    {
        if (!animationDone) return;

        // 도착 위치에 있는 Tree를 찾는다
        Collider2D hit = Physics2D.OverlapPoint(targetPosition);
        if (hit != null && hit.TryGetComponent(out Tree tree))
        {
            tree.PickFruit(); // 열매 수확 & 상태 초기화
            Debug.Log($"[ChoppingState] {tree.name} → 열매 수확 완료 & 상태 초기화");
        }

        character.ChangeState(new IdleState(character));
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
