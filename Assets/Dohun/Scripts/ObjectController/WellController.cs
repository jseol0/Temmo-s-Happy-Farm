using System.Collections.Generic;
using UnityEngine;

public class WellController : BuildingEntity
{
    private List<CharacterController> comingCharacters = new();

    protected override void Awake()
    {
        base.Awake();
        sr = GetComponent<SpriteRenderer>();
        baseMat = sr.material;
    }


    protected override void Initialize()
    {
        base.Initialize();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.AddWell(this.transform);
        }
    }

    public override void DestroySelf()
    {
        base.DestroySelf();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.RemoveWell(this.transform);
        }
        Destroy(gameObject);
    }

    public override void EnterDestroySequence()
    {
        base.EnterDestroySequence();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.RemoveWell(this.transform);
        }

        if (comingCharacters.Count == 0) DestroySelf();
    }

    public override void ExitDestroySequence()
    {
        if (buildingState != BuildingState.DestroyQueued) return;
        base.ExitDestroySequence();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.AddWell(this.transform);
        }
    }

    public override void EnterMoveSequence(ConstructionFieldController field)
    {
        base.EnterMoveSequence(field);
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.RemoveWell(this.transform);
        }
        if(comingCharacters.Count == 0) OnReadyToMove();
    }

    public override void ExitMoveSequence()
    {
        if (buildingState != BuildingState.MoveQueued) return;
        base.ExitMoveSequence();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.AddWell(this.transform);
        }
    }

    public override void OnReadyToMove()
    {
        base.OnReadyToMove();
        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.AddWell(this.transform);
        }
    }

    private void OnTaskEnqueued(TaskEnquedToWellOrStorage e)
    {
        if (e.WellTransform == this.transform)
        {
            comingCharacters.Add(e.Character);
        }
    }

    private void OnTaskCompleted(TaskCompletedWellOrStorage e)
    {
        if (comingCharacters.Contains(e.Character))
        {
            comingCharacters.Remove(e.Character);
        }

        if (comingCharacters.Count == 0)
        {
            if (buildingState == BuildingState.DestroyQueued)
            {
                DestroySelf();
                return;
            }
            if (buildingState == BuildingState.MoveQueued)
            {
                OnReadyToMove();
                return;
            }
        }
    }


    protected override void OnEnable()
    {
        base.OnEnable();
        EventManager.AddListener<TaskEnquedToWellOrStorage>(OnTaskEnqueued);
        EventManager.AddListener<TaskCompletedWellOrStorage>(OnTaskCompleted);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        EventManager.RemoveListener<TaskEnquedToWellOrStorage>(OnTaskEnqueued);
        EventManager.RemoveListener<TaskCompletedWellOrStorage>(OnTaskCompleted);
    }

    public override object CaptureState()
    {
        var data = new CommonBuildingSaveData();
        data = CaptureCommonState();

        return data;
    }

    public override void RestoreState(object state)
    {
        var data = (CommonBuildingSaveData)state;
        RestoreCommonState(data);
    }
}
