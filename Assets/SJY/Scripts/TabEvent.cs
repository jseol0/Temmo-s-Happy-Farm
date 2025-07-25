using UnityEngine;
using DG.Tweening;
using Gpm.Ui;
using Gpm.Ui.Internal;
using NUnit.Framework;

public class TabEvent : MonoBehaviour
{
    private TabController tabController;
    public RectTransform tabRect;

    [Header("Farm Tab")]
    public GameObject[] farmTabs;

    [Header("Stor Tab")]
    public GameObject[] storeTabs;

    private void Start()
    {
        tabController = Object.FindFirstObjectByType<TabController>();
        if (tabController == null)
        {
            Debug.LogError("TabController not found in the scene.");
            return;
        }
    }

    public void Show()
    {
        tabRect.DOAnchorPosY(0f, 0.4f).SetEase(Ease.OutCubic);
    }

    public void Hide()
    {
        Tab selected = tabController.GetSelectedTab();

        tabRect.DOAnchorPosY(-480f, 0.3f).SetEase(Ease.InCubic);
        tabController.Deselect(selected);
    }

    public void ShowFarmTab()
    {
        SetGroupActive(farmTabs, true);

        Tab selected = tabController.GetSelectedTab();
        if (selected != null)
        {
            selected = tabController.GetTab(0);         //FarmPage
            selected.Select();
            selected.NotifyPage();
        }

        SetGroupActive(storeTabs, false);
    }

    public void ShowStoreTab()
    {
        SetGroupActive(storeTabs, true);

        Tab selected = tabController.GetSelectedTab();
        if (selected != null)
        {
            selected = tabController.GetTab(7);         //StorePage
            selected.Select();
            selected.NotifyPage();
        }

        SetGroupActive(farmTabs, false);
    }

    void SetGroupActive(GameObject[] group, bool isActive)
    {
        foreach (var obj in group)
        {
            if (obj != null)
                obj.SetActive(isActive);
        }
    }
}
