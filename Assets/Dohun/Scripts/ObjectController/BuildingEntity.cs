using System;
using UnityEngine;
using UnityEngine.EventSystems;


public class BuildingEntity : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, ISaveable, IDynamicSpawned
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

    [Header("외곽선 마테리얼")]
    [SerializeField] protected Material outlineMat;
    protected Material baseMat;

    protected string UniqueID = "";
    


    protected Vector2 baseOffset; // 좌상단 좌표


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

    public virtual void Destroy()
    {
        // 파괴 애니메이션 재생
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnPointerEnterEvent();
    }

    protected virtual void OnPointerEnterEvent()
    {
        if(outlineMat == null)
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
        OnPointerClickEvent();
    }

    protected virtual void OnPointerClickEvent()
    {
        // 클릭시 상호작용, 자식클래스에서 재정의
        Debug.Log($"{objectName} clicked");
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
