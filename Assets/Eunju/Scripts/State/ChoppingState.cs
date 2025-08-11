using UnityEditor.SceneManagement;
using UnityEngine;
using System.Collections;

public class ChoppingState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;
    bool isWaiting = false;

    public ChoppingState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Chop");

        // 타겟 오브젝트 방향을 바라보게 정렬
        Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
        Vector2 simpleDir = character.SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;
    }

    public void Update()
    {
        if (!animationDone || isWaiting) return;

        isWaiting = true;
        character.StartCoroutine(WaitAndProceed());
    }

    IEnumerator WaitAndProceed()
    {
        // 수확 처리
        if (character.currentTask.targetObject.TryGetComponent(out FruitTreeController fruitTree))
        {
            fruitTree.Shake();
            fruitTree.CompleteHarvest();

            // 벌목 횟수 증가
            character.IncrementChopCount();
        }

        yield return new WaitForSeconds(1f);  // 잠깐 대기

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
