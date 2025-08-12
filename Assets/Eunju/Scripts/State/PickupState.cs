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
        DroppedItemController item = character.currentTask.targetObject.GetComponent<DroppedItemController>();

        if (item != null)
        {
            // 만약 아이템이 나무에서 드롭된 것이라면, 나무에 알림을 보냅니다.
            if (item.ownerFruitTree != null)
            {
                item.ownerFruitTree.NotifyItemPickedUp(item); // 나무에게 픽업 완료 알림
            }
            // 만약 아이템이 밭에서 드롭된 것이라면, 기존 로직대로 FarmController에 알림을 보냅니다.
            else if (item.ownerFarm != null)
            {
                item.ownerFarm.NotifyPickupTaskComplete();
            }

            // 캐릭터에 아이템 데이터 저장 (옵션)
            character.carriedItem = item.Data;

            // 아이템 스프라이트를 가져와서 UI에 표시
            character.ItemBubble.ShowItemIcon(item.GetSprite());

            // 아이템을 주워서 비활성화 (오브젝트 풀 반환) 처리
            item.PickUp();

            // 줍는 애니메이션 시간으로 가정
            yield return new WaitForSeconds(1f);


            // 저장소로 이동하는 Storage 태스크를 큐에 추가
            //Debug.Log("[PickupState] 아이템 줍기 완료. Storage Task를 큐에 추가합니다.");

            Vector2 storagePos = character.storagePoint.position;
            Vector3Int cell = Pathfinding.Instance.tilemap.WorldToCell(storagePos);
            Vector3 center = Pathfinding.Instance.tilemap.GetCellCenterWorld(cell);

            Task storageTask = new Task(TaskType.Storage, center, character.storagePoint.gameObject);
            character.EnqueueTask(storageTask);

        }

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit()
    {

    }
}