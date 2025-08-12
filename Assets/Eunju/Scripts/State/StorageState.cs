using System.Collections;
using UnityEngine;

public class StorageState : IState
{
    CharacterController character;
    bool isStoring = false;

    public StorageState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        //Debug.Log("[StorageState] Enter - 창고 도착");
        character.anim.SetBool("IsMoving", false);

        // 타겟 오브젝트 방향을 바라보게 정렬
        Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
        Vector2 simpleDir = character.SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;
    }

    public void Update()
    {
        if (!isStoring)
        {
            isStoring = true;
            character.StartCoroutine(StoreRoutine());
        }
    }

    IEnumerator StoreRoutine()
    {
        // 캐릭터가 들고 있던 아이템 정보를 처리
        if (character.carriedItem != null)
        {
            // 인벤토리 등 저장소에 아이템을 추가하는 로직을 여기에 구현
            Debug.Log($"[StorageState] {character.carriedItem.name} 저장 완료!");
            character.carriedItem = null; // 아이템을 내려놓음

            character.ItemBubble.HideItemIcon();
        }

        yield return new WaitForSeconds(1.2f);  // 저장 시간 대기
                                                //Debug.Log("[StorageState] 저장 완료!");

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
