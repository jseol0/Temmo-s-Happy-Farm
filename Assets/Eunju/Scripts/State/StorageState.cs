using System.Collections;
using UnityEngine;

public class StorageState : IState
{
    CharacterController character;

    public StorageState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", false);

        // 타겟 오브젝트 방향을 바라보게 정렬
        Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
        Vector2 simpleDir = character.SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;

        character.StartCoroutine(StoreRoutine());
    }

    public void Update()
    {

    }

    IEnumerator StoreRoutine()
    {
        if (character.carriedItem != null)
        {
            // 아이템 추가
            // 아이템 추가
            if (character.carriedItem.DataType == DataType.CropData)
            {
                SaveManager.Instance.nowPlayer.AddCrop(character.carriedItem.index);
                GameManager.Instance.AddCropPoint((int)character.carriedItem.SellPrice);
            }
            else if (character.carriedItem.DataType == DataType.FruitData)
            {
                SaveManager.Instance.nowPlayer.AddFruit(character.carriedItem.index);
                GameManager.Instance.AddTreePoint((int)character.carriedItem.SellPrice);
            }

            character.carriedItem = null; // 아이템 내려놓음

            character.ItemBubble.HideItemIcon();
        }

        yield return new WaitForSeconds(1.2f); // 저장 시간
                                               // Debug.Log("[StorageState] 저장 완료!");

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
