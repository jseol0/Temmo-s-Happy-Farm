using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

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
            else if (character.carriedItem.DataType == DataType.AnimalItemData)
            {
                if (character.carriedItem.index == 0)
                {
                    SaveManager.Instance.nowPlayer.AddAnimalItem(0); // Egg
                    GameManager.Instance.AddCropPoint(500);
                }
                else if (character.carriedItem.index == 1)
                {
                    SaveManager.Instance.nowPlayer.AddAnimalItem(1); // Milk
                    GameManager.Instance.AddCropPoint(1200);
                }

            }

            // 작업 완료 처리
            if (character.droppedItem.ownerFruitTree != null)
                character.droppedItem.ownerFruitTree.NotifyItemPickedUp(character.droppedItem);
            else if (character.droppedItem.ownerFarm != null)
            {
                Debug.Log($"{character.droppedItem.ownerFarm.name}");
                Debug.Log($"{character.droppedItem.ownerCropField.name}");
                character.droppedItem.ownerFarm.NotifyPickupTaskComplete();
                character.droppedItem.ownerCropField.NotifyPickupTaskComplete();
            }
            character.carriedItem = null; // 아이템 내려놓음
            character.droppedItem.Release(); // 드랍된 아이템 풀로 리턴
            character.droppedItem = null;

            // 저장작업 완료 이벤트 트리거
            EventManager.Trigger(new TaskCompletedWellOrStorage(character));

            character.ItemBubble.HideItemIcon();
        }

        yield return new WaitForSeconds(1.2f); // 저장 시간
                                               //Debug.Log("[StorageState] 저장 완료!");

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
