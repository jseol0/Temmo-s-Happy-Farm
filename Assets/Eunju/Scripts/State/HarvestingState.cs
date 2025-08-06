using UnityEditor.SceneManagement;
using UnityEngine;

public class HarvestingState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;

    public HarvestingState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Hoe");

        character.anim.SetBool("IsMoving", false);

        // 수확 로직은 나중에 구현 (작물 정보, 창고 등 필요)
    }

    public void Update()
    {
        if (!animationDone) return;  // 애니메이션이 끝날 때까지 대기

        if (character.currentTask.targetObject.TryGetComponent(out CropFieldController cropTile))
        {
            cropTile.NotifyHarvestedToFarm();  // 타일 상태 변경 & FarmController에게 알림
        }

        // Storage Task를 캐릭터 큐에 바로 넣기 (TaskManager 등록 X)
        Vector2 storagePos = character.storagePoint.position;
        Task storageTask = new Task(TaskType.Storage, storagePos);
        character.EnqueueTask(storageTask);

        Debug.Log($"[HarvestingState] Storage Task 캐릭터에게 직접 큐잉됨!");

        character.CompleteCurrentTaskAndIdle();

    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
