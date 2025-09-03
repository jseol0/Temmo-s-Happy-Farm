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
        if (character.carriedItems.Count > 0)
        {

            // 아이템 추가
            foreach (var data in character.carriedItems)
            {
                if (data.DataType == DataType.CropData)
                {
                    SaveManager.Instance.nowPlayer.AddCrop(data.index);
                    GameManager.Instance.AddCropPoint((int)data.SellPrice);
                }
                else if (data.DataType == DataType.FruitData)
                {
                    SaveManager.Instance.nowPlayer.AddFruit(data.index);
                    GameManager.Instance.AddTreePoint((int)data.SellPrice);
                }
                else if (data.DataType == DataType.AnimalItemData)
                {
                    if (data.index == 0)
                    {
                        SaveManager.Instance.nowPlayer.AddAnimalItem(0); // Egg
                        GameManager.Instance.AddCropPoint(500);
                    }
                    else if (data.index == 1)
                    {
                        SaveManager.Instance.nowPlayer.AddAnimalItem(1); // Milk
                        GameManager.Instance.AddCropPoint(1200);
                    }
                }
            }

            // 드랍된 아이템 처리
            foreach (var dropped in character.droppedItems)
            {
                if (dropped.ownerFruitTree != null)
                    dropped.ownerFruitTree.NotifyItemPickedUp(dropped);
                else if (dropped.ownerFarm != null)
                {
                    dropped.ownerFarm.NotifyPickupTaskComplete();
                    dropped.ownerCropField.NotifyPickupTaskComplete();
                }

                dropped.Release(); // 풀로 반환
            }

            // 캐릭터 상태 초기화
            character.carriedItems.Clear();
            character.droppedItems.Clear();
            character.ItemBubble.HideItemIcon();

            // 저장작업 완료 이벤트 트리거
            EventManager.Trigger(new TaskCompletedWellOrStorage(character));
        }

        yield return new WaitForSeconds(1.2f); // 저장 시간

        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
