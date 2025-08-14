using UnityEngine;

/// Ÿ�Ͽ� ���� �ִ� ����. �ִϸ��̼��� ������ ���� �ְ� ���� ����.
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


        // ���� �����ϸ� �ٷ� �칰�� �̵��ϴ� ����
        if (character.currentWater <= 0)
        {
            // ���� ���ֱ� Task�� ����
            TaskManager.Instance.RemoveTask(character.currentTask);

            // �칰 ��ġ�� ã��, �� ä��� �۾��� ����
            Transform closestWell = LocationManager.Instance.GetClosestWell(character.transform.position);
            if (closestWell != null)
            {
                Task fillWaterTask = new Task(TaskType.FillWater, closestWell.position, closestWell.gameObject);
                character.currentTask = fillWaterTask;

                // �칰�� ���� ��θ� ã�� ���� ��ȯ
                var path = Pathfinding.Instance.FindPath(character.transform.position, fillWaterTask.targetPosition);
                if (path != null && path.Count > 0)
                {
                    character.ChangeState(new FollowPathState(character, fillWaterTask, path));
                }
                else
                {
                    Debug.LogWarning("[WateringState] �칰�� ���� ��� ����");
                    character.ChangeState(new IdleState(character));
                }
            }
            else
            {
                Debug.LogWarning("[WateringState] �ֺ��� �칰�� ����");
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
