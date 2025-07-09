using UnityEngine;
using UnityEngine.EventSystems;


public class BuildingEntity : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] public BuildingData data;
    [SerializeField] protected Vector2 size;
    public Vector2 Size => size;
    [SerializeField] protected bool interactable;
    [SerializeField] protected string objectName;
    [SerializeField] protected string tooltipString;

    [Header("외곽선 마테리얼")]
    [SerializeField] protected Material outlineMat;
    protected Material baseMat;

    

    protected Vector2 baseOffset; // 좌상단 좌표

    protected Animator anim;
    protected SpriteRenderer sr;

    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        baseMat = sr.material;
    }

    protected virtual void Update()
    {
    }

    public virtual void SetUp(Vector2 offset)
    {
        baseOffset = offset;
        // 건설 애니메이션 재생
        // 건설 애니메이션 마지막 프레임에 애니매이션 이벤트로 OnBuildingAnimationEnd()
    }


    private void OnBuildingAnimationEnd()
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
}
