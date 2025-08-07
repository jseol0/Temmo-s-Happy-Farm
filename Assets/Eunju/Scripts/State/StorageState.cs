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

        // 타겟 오브젝트 방향을 바라보게 정렬
        Vector2 dir = (character.currentTask.targetObject.transform.position - character.transform.position).normalized;
        Vector2 simpleDir = character.SimplifyDirection(dir);

        character.anim.SetFloat("MoveX", simpleDir.x);
        character.anim.SetFloat("MoveY", simpleDir.y);
        character.lastMoveDir = simpleDir;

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
        yield return new WaitForSeconds(1.2f);  // 저장 시간 대기
        Debug.Log("[StorageState] 저장 완료!");
        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }
}
