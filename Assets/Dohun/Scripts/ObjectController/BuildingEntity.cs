using System;
using System.Collections;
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
    [SerializeField] protected SpriteRenderer sr;
    [SerializeField] protected Animator anim;
    [SerializeField] public BuildingData buildingData;
    [SerializeField] protected Vector2 size;
    [SerializeField] protected string PrefabName;

    public Vector2 Size => size;
    [SerializeField] protected bool interactable;
    protected string objectName;
    protected string description;

    protected BuildingDestructionMarker marker;

    protected BuildingState buildingState = BuildingState.None;

    protected ConstructionFieldController fieldToMove;

    [Header("외곽선 마테리얼")]
    [SerializeField] protected Material outlineMat;
    protected Material baseMat;

    protected string UniqueID = "";



    protected Vector2 baseOffset; // 좌상단 좌표

    //public abstract void EnterMoveSequence();
    //public abstract void ExitMoveSequence();

    public virtual void EnterDestroySequence()
    {
        if (buildingState != BuildingState.None) return;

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

    public virtual void EnterMoveSequence(ConstructionFieldController field)
    {
        if (buildingState != BuildingState.None) return;

        fieldToMove = field;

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

        buildingState = BuildingState.None;
    }

    public virtual void OnReadyToMove()
    {
        if (buildingState != BuildingState.MoveQueued) return;
        transform.position = fieldToMove.transform.position;
        fieldToMove.DestorySelf();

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
    }

    protected virtual void Start()
    {
        objectName = buildingData.name;
        description = buildingData.DescriptionString;
    }

    protected virtual void OnDestroy()
    {

    }

    protected virtual void OnEnable()
    {
        if (BuildManager.Instance != null) BuildManager.Instance.AddBuildingList(gameObject);
        else StartCoroutine(RegisterNextFrame());
    }

    protected virtual void OnDisable()
    {
        BuildManager.Instance.RemoveBuildingFromList(gameObject);
    }

    private IEnumerator RegisterNextFrame()
    {
        yield return null;
        BuildManager.Instance.AddBuildingList(gameObject);
    }


    protected virtual void Update()
    {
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
}
