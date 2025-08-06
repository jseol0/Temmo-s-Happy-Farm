using UnityEngine;

public class StorageState : IState
{
    CharacterController character;
    Vector3 storagePosition;

    public StorageState(CharacterController character, Vector3 storagePosition)
    {
        this.character = character;
        this.storagePosition = storagePosition;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", true);
    }

    public void Update()
    {
        float dist = Vector3.Distance(character.transform.position, storagePosition);

        if (dist > character.stopDistance)
        {
            Vector2 dir = (storagePosition - character.transform.position).normalized;
            character.transform.position += (Vector3)dir * character.moveSpeed * Time.deltaTime;

            character.lastMoveDir = dir;
            character.anim.SetFloat("MoveX", dir.x);
            character.anim.SetFloat("MoveY", dir.y);
        }
        else
        {
            Debug.Log($"[StorageState] 창고 도착! 아이템 저장 완료");

            // 여기서 아이템을 창고에 저장하는 로직 추가 가능

            character.CompleteCurrentTaskAndIdle();
        }
    }

    public void Exit()
    {
        character.anim.SetBool("IsMoving", false);
    }
}
