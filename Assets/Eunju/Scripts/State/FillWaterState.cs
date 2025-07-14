using System.Collections;
using UnityEngine;

/// 캐릭터가 우물에 가서 물을 채우는 FSM 상태
public class FillWaterState : IState
{
    CharacterController character;
    bool isFilling = false;

    public FillWaterState(CharacterController character)
    {
        this.character = character;
    }

    public void Enter()
    {
        character.anim.SetBool("IsMoving", true);
    }

    public void Update()
    {
        Vector3 target = character.wellTarget.position;
        float dist = Vector3.Distance(character.transform.position, target);

        if (dist > character.stopDistance)
        {
            Vector2 dir = (target - character.transform.position).normalized;
            character.transform.position += (Vector3)dir * character.moveSpeed * Time.deltaTime;

            character.lastMoveDir = dir;
            character.anim.SetFloat("MoveX", dir.x);
            character.anim.SetFloat("MoveY", dir.y);
        }
        else if (!isFilling)
        {
            character.anim.SetBool("IsMoving", false);
            isFilling = true;
            character.StartCoroutine(FillRoutine());
        }
    }

    IEnumerator FillRoutine()
    {
        character.anim.SetTrigger("Water"); // 채우기 애니메이션
        yield return new WaitForSeconds(1f); // 실제 물 채우는 시간
        character.currentWater = character.maxWater; // 최대 물량으로 회복
        character.ChangeState(new IdleState(character));
    }

    public void Exit() { }
}
