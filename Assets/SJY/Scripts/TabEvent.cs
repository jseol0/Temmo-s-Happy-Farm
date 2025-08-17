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

    public int[] farmPosX = { -400, -267, -134, 0, 134, 267, 400 };
    public int[] storePosX = { -400, -200, 0, 200, 400 };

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
        if (selected == null) return;
        tabRect.DOAnchorPosY(-480f, 0.3f).SetEase(Ease.InCubic);
        if (selected == null) return;
        tabController.Deselect(selected);
    }

    public void ShowFarmTab()
    {
        SetGroupActive(storeTabs, false);

        SetGroupActive(farmTabs, true);

        Tab selected = tabController.GetSelectedTab();
        if (selected != null)
        {
            selected = tabController.GetTab(0);         //FarmPage
            selected.Select();
            selected.NotifyPage();
        }


    }

    public void ShowStoreTab()
    {
        SetGroupActive(farmTabs, false);

        SetGroupActive(storeTabs, true);

        Tab selected = tabController.GetSelectedTab();
        if (selected != null)
        {
            selected = tabController.GetTab(8);         //StorePage
            selected.Select();
            selected.NotifyPage();
        }


    }

    void SetGroupActive(GameObject[] group, bool isActive)
    {
        foreach (var obj in group)
        {
            if (obj != null)
                obj.SetActive(isActive);
        }
    }

    public void SetTabPosX(bool isFarmCamera)
    {
        if (!isFarmCamera)
        {
            for (int i = 0; i < farmTabs.Length; i++)
            {
                farmTabs[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(farmPosX[i], 480f);
            }
        }
        else
        {
            for (int i = 0; i < storeTabs.Length; i++)
            {
                storeTabs[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(storePosX[i], 480f);
            }
        }
    }
}
