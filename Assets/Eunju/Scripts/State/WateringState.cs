using UnityEngine;

/// 타일에 물을 주는 상태. 애니메이션이 끝나면 물을 주고 물량 차감.
public class WateringState : IState
{
    CharacterController character;
    bool animationDone = false;
    Vector3 targetPosition;

    public WateringState(CharacterController character, Vector3 targetPosition)
    {
        this.character = character;
        this.targetPosition = targetPosition;
    }

    public void Enter()
    {
        character.anim.SetTrigger("Water");
    }

    public void Update()
    {
        if (!animationDone) return;

        if (character.currentTask.targetObject.TryGetComponent(out CropFieldController cropTile))
        {
            cropTile.NotifyWateredToFarm();

            // 물 주기 횟수 증가
            character.IncrementWaterCount();
        }

        character.currentWater--;

        // 물 부족 → 우물 이동 후 다시 작업
        if (character.currentWater <= 0)
        {
            // 현재 물주기 Task는 제거
            TaskManager.Instance.RemoveTask(character.currentTask);
            // 대신 우물 이동 Task만 수행

            Transform closestWell = LocationManager.Instance.GetClosestWell(character.transform.position);
            if (closestWell != null)
            {
                Task fillWaterTask = new Task(TaskType.FillWater, closestWell.position, closestWell.gameObject);
                character.currentTask = fillWaterTask;

                var path = Pathfinding.Instance.FindPath(character.transform.position, fillWaterTask.targetPosition);
                if (path != null && path.Count > 0)
                {
                    character.ChangeState(new FollowPathState(character, fillWaterTask, path));
                }
                else
                {
                    Debug.LogWarning("[WateringState] 우물로 가는 경로 없음");
                    character.ChangeState(new IdleState(character));
                }
            }
            else
            {
                Debug.LogWarning("[WateringState] 주변에 우물이 없음");
                character.ChangeState(new IdleState(character));
            }

            return;
        }


        character.CompleteCurrentTaskAndIdle();
    }

    public void Exit() { }

    public void OnAnimationComplete()
    {
        animationDone = true;
    }
}
