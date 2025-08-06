using UnityEditor.SceneManagement;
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
        if (character.currentTask.targetObject.TryGetComponent(out FruitTreeController fruitTree))
        {
            fruitTree.Shake();
            fruitTree.CompleteHarvest();  // 과일 나무 수확 처리
        }

        // 벌목 후 Storage Task 자동 추가
        Vector2 storagePos = character.storagePoint.position;
        Task storageTask = new Task(TaskType.Storage, storagePos);
        character.EnqueueTask(storageTask);

        Debug.Log($"[ChoppingState] Storage Task 캐릭터에게 직접 큐잉됨!");


        // 작업 종료 처리
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
