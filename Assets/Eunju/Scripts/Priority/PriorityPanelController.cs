using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class PriorityPanelController : MonoBehaviour
{
    public List<PriorityItemUI> items;
    public TaskSelector taskSelector;

    void Start()
    {
        foreach (var item in items)
        {
            item.Init(this);
        }
        
        SaveManager.Instance.OnPlayerDataLoaded += (playerData) => RefreshUIFromSelector();

        RefreshUIFromSelector();
    }

    private void OnDestroy()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.OnPlayerDataLoaded -= (playerData) => RefreshUIFromSelector();
        }
    }

    public void RefreshUIFromSelector()
    {
        if (taskSelector == null || taskSelector.taskGroupPriorities.Count == 0) return;

        items = items.OrderBy(item => taskSelector.taskGroupPriorities[item.taskGroup]).ToList();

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
        Debug.Log("[우선순위 UI] 우선순위 갱신 호출됨");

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
