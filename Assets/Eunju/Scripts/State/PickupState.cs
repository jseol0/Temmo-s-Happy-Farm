using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PickupState : IState
{
    private CharacterController character;

    public PickupState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        // Task의 타겟 오브젝트 방향을 바라보게 애니메이션 설정
        if (character.currentTask.targetObject != null)
        {
            Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
            Vector2 simpleDir = character.SimplifyDirection(dir);
            character.anim.SetFloat("MoveX", simpleDir.x);
            character.anim.SetFloat("MoveY", simpleDir.y);
        }

        // 아이템 줍는 코루틴 시작
        character.StartCoroutine(PickupRoutine());
    }

    public void Update()
    {

    }

    private IEnumerator PickupRoutine()
    {
        // 줍는 애니메이션 시간으로 가정
        yield return new WaitForSeconds(0.2f);

        // DroppedItemController item = character.currentTask.targetObject.GetComponent<DroppedItemController>();
        // character.inventory.AddItem(item.PickUp());
        // 아이템을 캐릭터 상단에 표시
        // 드롭된 아이템 오브젝트를 비활성화 (오브젝트 풀 반환)

        Debug.Log("[PickupState] 아이템 줍기 완료. Storage Task를 큐에 추가합니다.");

        Vector2 storagePos = character.storagePoint.position;
        Vector3Int cell = Pathfinding.Instance.tilemap.WorldToCell(storagePos);
        Vector3 center = Pathfinding.Instance.tilemap.GetCellCenterWorld(cell);

        Task storageTask = new Task(TaskType.Storage, center, character.storagePoint.gameObject);
        character.EnqueueTask(storageTask);

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit()
    {

    }
}