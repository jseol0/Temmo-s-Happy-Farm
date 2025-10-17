using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public enum BuildingState
{
    None,
    DestroyQueued,
    MoveQueued,
}
public abstract class BuildingEntity : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, ISaveable, IDynamicSpawned
{
    public SpriteRenderer sr;
    [SerializeField] protected Animator anim;
    [SerializeField] public BuildingData buildingData;
    [SerializeField] protected Vector2 size;
    [SerializeField] protected string PrefabName;

    public Vector2 Size => size;
    [SerializeField] protected bool interactable;
    protected string objectName;
    protected string description;
    protected bool isBuildCompleted = false;

    protected BuildingDestructionMarker marker;

    protected BuildingState buildingState = BuildingState.None;

    protected ConstructionFieldController fieldToMove;

    [Header("외곽선 마테리얼")]
    [SerializeField] protected Material outlineMat;
    protected Material baseMat;

    protected string UniqueID = "";

    private PlacementUI placementUI;
    private bool isPlacementUIOnThis;


    private LayerMask layerMask;

    protected Vector2 baseOffset; // 좌상단 좌표

    //public abstract void EnterMoveSequence();
    //public abstract void ExitMoveSequence();

    public virtual void EnterDestroySequence()
    {
        //if (buildingState != BuildingState.None) return;
        if (buildingState == BuildingState.MoveQueued)
        {
            ExitMoveSequence();
        }

        if (marker == null)
        {
            marker = BuildManager.Instance.GetDestructionMarker();
        }
        marker.AttachMarker(this);

        buildingState = BuildingState.DestroyQueued;
        Debug.Log($"{name} : 파괴 예정");
    }
    public virtual void ExitDestroySequence()
    {
        if (buildingState != BuildingState.DestroyQueued) return;

        if (marker != null)
        {
            marker.DetachMarker();
            marker = null;
        }

        buildingState = BuildingState.None;
    }

    public CommonBuildingSaveData CaptureCommonState()
    {
        var data = new CommonBuildingSaveData();
        data.State = buildingState;
        if (fieldToMove != null) data.moveDestination = fieldToMove.transform.position;

        return data;
    }

    public void RestoreCommonState(CommonBuildingSaveData data)
    {
        switch (data.State)
        {
            case BuildingState.None:
                break;
            case BuildingState.DestroyQueued:
                EnterDestroySequence();
                break;
            case BuildingState.MoveQueued:
                var field = BuildManager.Instance.BuildConstructionFieldForMove(buildingData.type, data.moveDestination);
                fieldToMove = field;
                EnterMoveSequence(field);
                break;
        }
    }

    public void OnMoveButtonClicked()
    {
        GameManager.Instance.StartBuildingMovePreview(this);
        if (placementUI) placementUI.Hide();
    }

    public void OnDestroyButtonClicked()
    {
        EnterDestroySequence();
        if (placementUI) placementUI.Hide();
    }


    public void OnPlacementUIHide()
    {
        isPlacementUIOnThis = false;
    }

    public virtual void EnterMoveSequence(ConstructionFieldController field)
    {
        if (buildingState == BuildingState.DestroyQueued)
            ExitDestroySequence();
        if (buildingState == BuildingState.MoveQueued)
            fieldToMove.Release();

        fieldToMove = field;
        Debug.Log($"Entering movesequence : field ID : {field.GetUniqueID()}");

        if (marker == null)
        {
            marker = BuildManager.Instance.GetDestructionMarker();
        }
        marker.AttachMarker(this);

        buildingState = BuildingState.MoveQueued;
    }

    public virtual void ExitMoveSequence()
    {
        if (buildingState != BuildingState.MoveQueued) return;

        if (marker != null)
        {
            marker.DetachMarker();
            marker = null;
        }

        if (fieldToMove)
            fieldToMove.Release();

        buildingState = BuildingState.None;
    }

    public virtual void OnReadyToMove()
    {
        if (buildingState != BuildingState.MoveQueued) return;
        transform.position = fieldToMove.transform.position;

        Debug.Log($"OnReadyToMove, Releasing field : unique ID : {fieldToMove.GetUniqueID()}");
        fieldToMove.Release();

        if (marker != null)
        {
            marker.DetachMarker();
            marker = null;
        }

        buildingState = BuildingState.None;
    }


    public void CancelDestroyOrMove()
    {
        switch (buildingState)
        {
            case BuildingState.None:
                break;
            case BuildingState.DestroyQueued:
                ExitDestroySequence();
                break;
            case BuildingState.MoveQueued:
                ExitMoveSequence();
                break;
        }

    }




    protected virtual void Awake()
    {
        baseMat = sr.material;

        if (string.IsNullOrEmpty(GetUniqueID()))
        {
            SetUniqueID(Guid.NewGuid().ToString());
            Debug.Log($"{name} 오브젝트의 Unique ID는 {UniqueID}입니다");
        }
        if (BuildManager.Instance != null) BuildManager.Instance.AddBuildingList(gameObject);
        else StartCoroutine(RegisterNextFrame());


        layerMask = LayerMask.GetMask("Placeable");

        if (!placementUI)
            placementUI = UnityEngine.Object.FindFirstObjectByType<PlacementUI>(FindObjectsInactive.Include);
    }

    protected virtual void Start()
    {
        objectName = buildingData.name;
        description = buildingData.DescriptionString;
    }

    protected virtual void OnDestroy()
    {

        BuildManager.Instance.RemoveBuildingFromList(gameObject);
    }

    protected virtual void OnEnable()
    {
    }

    protected virtual void OnDisable()
    {
    }

    private IEnumerator RegisterNextFrame()
    {
        yield return null;
        BuildManager.Instance.AddBuildingList(gameObject);
    }


    protected virtual void Update()
    {
        if (isPlacementUIOnThis && Input.GetMouseButtonDown(1))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var hits = Physics2D.OverlapPointAll(mousePos, layerMask);
            bool isOnThis = false;
            foreach (var hit in hits)
            {
                if (hit.transform == this.transform || hit.transform.IsChildOf(transform))
                {
                    isOnThis = true;
                    break;
                }
            }
            if (!isOnThis)
                placementUI.Hide();
        }
    }

    public virtual void SetUp(Vector2 offset)
    {
        baseOffset = offset;
        transform.position = baseOffset;
        Initialize();
    }

    protected virtual void Initialize()
    {

    }

    public virtual void DestroySelf()
    {
        if (marker != null)
        {
            marker.DetachMarker();
            marker = null;
        }

        if (placementUI && placementUI.GetTarget() == transform)
        {
            //파괴될 때 PlacementUI가 이 오브젝트에 표시되고있는 경우
            placementUI.Hide();
        }

        // 파괴 애니메이션 재생
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnPointerEnterEvent();
    }

    protected virtual void OnPointerEnterEvent()
    {
        if (outlineMat == null)
            Debug.LogWarning($"{gameObject.name} : 아웃라인 메테리얼이 비어있습니다 ");
        // 마우스 오버시 테두리 및 툴팁 표시
        sr.material = outlineMat;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnPointerExitEvent();
    }

    protected virtual void OnPointerExitEvent()
    {
        // 마우스 오버 종료시 테두리 및 툴팁 끄기
        sr.material = baseMat;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            OnLeftClick(eventData);
        else if (eventData.button == PointerEventData.InputButton.Right)
            OnRightClick(eventData);
    }

    protected virtual void OnLeftClick(PointerEventData eventData)
    {
        // 좌클릭시 상호작용, 자식클래스에서 재정의
        Debug.Log($"{objectName} Left clicked");


        if (GameManager.Instance.IsDestroyBuildingMode)
            EnterDestroySequence();
        //else if(GameManager.Instance.IsMoveBuildingMode)
        //    enter
    }

    protected virtual void OnRightClick(PointerEventData eventData)
    {
        // 우클릭시 상호작용, 자식클래스에서 재정의
        Debug.Log($"{objectName} Right clicked");

        if (isPlacementUIOnThis) // 이미 우클릭해서 배치UI가 있을때 다시 우클릭하면 이동/삭제 대기상태 취소
        {
            if (buildingState == BuildingState.DestroyQueued)
                ExitDestroySequence();
            else if (buildingState == BuildingState.MoveQueued)
                ExitMoveSequence();
            placementUI.Hide();
            return;
        }

        if (placementUI)
        {
            isPlacementUIOnThis = true;
            placementUI.gameObject.SetActive(true);
            placementUI.FollowTarget(transform);
            placementUI.SetupButtons(
                gameObject,
                onConfirm: _ => OnMoveButtonClicked(),
                onDelete: _ => OnDestroyButtonClicked()
            );
        }
    }

    public string GetUniqueID()
    {
        return UniqueID;
    }

    public virtual object CaptureState()
    {
        return null;
    }

    public virtual void RestoreState(object state)
    {

    }

    public string GetPrefabName()
    {
        return PrefabName;
    }

    public void SetUniqueID(string id)
    {
        UniqueID = id;
    }

    public void SetPrefabName(string name)
    {
        PrefabName = name;
    }

    public void MarkCompleted()
    {
        isBuildCompleted = true;
    }
}
