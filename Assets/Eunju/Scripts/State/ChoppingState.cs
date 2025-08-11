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

        yield return new WaitForSeconds(0.5f);  // 잠깐 대기
/*
        // Storage Task 큐에 추가
        Vector2 storagePos = character.storagePoint.position;
        Vector3Int cell = Pathfinding.Instance.tilemap.WorldToCell(storagePos);
        Vector3 center = Pathfinding.Instance.tilemap.GetCellCenterWorld(cell);

        Task storageTask = new Task(TaskType.Storage, center, character.storagePoint.gameObject);
        character.EnqueueTask(storageTask);

        //Debug.Log($"[ChoppingState] Storage Task 캐릭터에게 직접 큐잉됨!");
*/
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
