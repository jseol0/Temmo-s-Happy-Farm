using System.Collections.Generic;
using UnityEngine;

public class PriorityPanelController : MonoBehaviour
{
    public List<PriorityItemUI> items; // Inspector에서 5개 직접 연결
    public TaskSelector taskSelector;  // 연결 필요

    void Start()
    {
        foreach (var item in items)
        {
            item.Init(this);
            Debug.Log($"[Init] {item.taskGroup} 연결됨");  // 이거 추가!
        }

        UpdateUIOrder();
    }

    public void MoveItem(PriorityItemUI item, int direction)
    {
        int index = items.IndexOf(item);
        int newIndex = index + direction;

        if (newIndex < 0 || newIndex >= items.Count) return;

        (items[index], items[newIndex]) = (items[newIndex], items[index]);
        UpdateUIOrder();
        UpdateSelectorPriorities();
    }

    void UpdateUIOrder()
    {
        for (int i = 0; i < items.Count; i++)
        {
            items[i].transform.SetSiblingIndex(i);
            items[i].SetOrderText(i + 1);
        }
    }

    void UpdateSelectorPriorities()
    {
        Debug.Log("[우선순위 UI] 우선순위 갱신 호출됨");  // 이거 추가

        for (int i = 0; i < items.Count; i++)
        {
            var group = items[i].taskGroup;
            taskSelector.taskGroupPriorities[group] = i + 1;
        }

        var character = taskSelector.GetComponent<CharacterController>();
        if (character != null && character.role == CharacterRole.Main)
        {
            character.taskQueue.Clear();
            Debug.Log("[우선순위 UI] Main 캐릭터 작업 큐 초기화됨");
        }
    }
}
