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
        Debug.Log("[StorageState] Enter - 창고 도착");
        character.anim.SetBool("IsMoving", false);

        // 타겟 오브젝트 방향을 바라보게 정렬
        Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
        Vector2 simpleDir = character.SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;

        // Enter에서 저장소에 도착했으므로, 바로 저장 코루틴을 시작
        character.StartCoroutine(StoreRoutine());
    }

    public void Update()
    {

    }

    IEnumerator StoreRoutine()
    {
        Debug.Log("[StorageState] StoreRoutine 시작 - 아이템 저장 처리.");

        if (character.carriedItem != null)
        {
            // 아이템 추가
            if (character.carriedItem.DataType == DataType.CropData)
                SaveManager.Instance.nowPlayer.CropCount[character.carriedItem.index]++;
            else if (character.carriedItem.DataType == DataType.FruitData)
                SaveManager.Instance.nowPlayer.FruitCount[character.carriedItem.index]++;


            character.carriedItem = null; // 아이템 내려놓음

            character.ItemBubble.HideItemIcon();
        }

        yield return new WaitForSeconds(1.2f); // 저장 시간
                                                Debug.Log("[StorageState] 저장 완료!");

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
