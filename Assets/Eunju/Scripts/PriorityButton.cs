using UnityEngine;
using UnityEngine.EventSystems;

/// 우선순위 조정 UI에 사용되는 버튼
/// 드래그를 통해 버튼 순서를 바꾸면 해당 캐릭터의 그룹 우선순위가 변경됨
public class PriorityButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TaskGroup taskGroup;                      // 이 버튼이 나타내는 작업 그룹
    public TaskSelector ownerSelector;               // 이 버튼이 적용할 TaskSelector (캐릭터별)

    private RectTransform rt;
    private Transform parent;
    private int siblingIndex;
    private Vector2 originalPosition;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        siblingIndex = transform.GetSiblingIndex();
        parent = transform.parent;
        originalPosition = rt.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rt.anchoredPosition += eventData.delta / CanvasScale();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float closestDistance = float.MaxValue;
        int closestIndex = siblingIndex;

        for (int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i) == transform) continue;

            float dist = Vector2.Distance(rt.position, parent.GetChild(i).position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestIndex = i;
            }
        }

        // 버튼 위치 재정렬
        transform.SetSiblingIndex(closestIndex);
        rt.anchoredPosition = originalPosition;

        // 우선순위 갱신
        UpdatePriorities();
    }

    void UpdatePriorities()
    {
        if (ownerSelector == null)
        {
            Debug.LogWarning($"[PriorityButton] ownerSelector가 설정되지 않았습니다: {gameObject.name}");
            return;
        }

        for (int i = 0; i < parent.childCount; i++)
        {
            var btn = parent.GetChild(i).GetComponent<PriorityButton>();
            if (btn != null && btn.ownerSelector == ownerSelector)
            {
                ownerSelector.taskGroupPriorities[btn.taskGroup] = i + 1;
            }
        }

        // 우선순위 적용 직후: 메인 캐릭터의 taskQueue 초기화 (다음 작업부터 새 기준)
        var character = ownerSelector.GetComponent<CharacterController>();
        if (character != null && character.role == CharacterRole.Main)
        {
            character.taskQueue.Clear();
            Debug.Log("[우선순위 변경] 메인 캐릭터의 taskQueue 초기화됨 → 다음 작업부터 새 기준 적용");
        }
    }

    float CanvasScale()
    {
        var canvas = GetComponentInParent<Canvas>();
        return canvas ? canvas.scaleFactor : 1f;
    }
}
