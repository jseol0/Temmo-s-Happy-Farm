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
            // 캐릭터에 아이템 데이터 저장
            character.carriedItem = item.Data;
            character.droppedItem = item;

            // 아이템 스프라이트를 가져와서 UI에 표시
            character.ItemBubble.ShowItemIcon(item.GetSprite());

            // 아이템을 주워서 보이지 않게 처리
            item.PickUp();

            // 줍는 애니메이션 시간으로 가정
            yield return new WaitForSeconds(1f);


            // �������� �̵��ϴ� Storage �½�ũ�� ť�� �߰�
            Transform closestStorage = LocationManager.Instance.GetClosestStorage(character.transform.position);
            if (closestStorage != null)
            {
                Vector2 storagePos = closestStorage.position;
                Vector3Int cell = Pathfinding.Instance.tilemap.WorldToCell(storagePos);
                Vector3 center = Pathfinding.Instance.tilemap.GetCellCenterWorld(cell);

                Task storageTask = new Task(TaskType.Storage, center, closestStorage.gameObject);
                character.EnqueueTask(storageTask);
            }
            else
            {
                Debug.LogWarning("[PickupState] �ֺ��� �������� ����! �������� ������ Idle�� ���ư�");
                character.carriedItem = null; // ������ ������
                character.ItemBubble.HideItemIcon();
                // ���� �ڵ����� Idle ���·� ����
            }

        }

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit()
    {

    }
}