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
            character.IncrementWaterCount();
        }

        character.currentWater--;


        // 물이 부족하면 바로 우물로 이동하는 로직
        if (character.currentWater <= 0)
        {
            // 현재 물주기 Task는 제거
            TaskManager.Instance.RemoveTask(character.currentTask);

            // 우물 위치를 찾고, 물 채우기 작업을 생성
            Transform closestWell = LocationManager.Instance.GetClosestWell(character.transform.position);
            if (closestWell != null)
            {
                Task fillWaterTask = new Task(TaskType.FillWater, closestWell.position, closestWell.gameObject);
                character.currentTask = fillWaterTask;

                // 우물로 가는 Task 발생 이벤트 트리거
                EventManager.Trigger(new TaskEnquedToWellOrStorage(closestWell, character));


                // 우물로 가는 경로를 찾아 상태 전환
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
