using System.Collections;
using UnityEngine;

public class StorageState : IState
{
    CharacterController character;
    bool isStoring = false;

    public StorageState(CharacterController character, Vector3 storagePosition)
    {
        this.character = character;
    }

    public void Enter()
    {
        Debug.Log("[StorageState] Enter - 창고 도착");
        character.anim.SetBool("IsMoving", false);
        character.anim.SetTrigger("Idle"); // 저장 애니메이션 없으면 Idle 유지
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
        yield return new WaitForSeconds(1.5f);  // 저장 시간 대기
        Debug.Log("[StorageState] 저장 완료!");
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
