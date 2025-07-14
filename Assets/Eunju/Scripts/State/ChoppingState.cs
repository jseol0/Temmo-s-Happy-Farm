using UnityEngine;

/// 도끼질(Chop) 작업 처리 상태
/// 도착 후 애니메이션이 끝나면 해당 위치의 나무 열매를 수확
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

        // 도착 위치에 있는 Tree를 탐색하여 열매 수확
        Collider2D hit = Physics2D.OverlapPoint(targetPosition);
        if (hit != null && hit.TryGetComponent(out Tree tree))
        {
            tree.PickFruit();
            Debug.Log($"[ChoppingState] {tree.name} → 열매 수확 완료");
        }

        // 작업 종료 처리
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
