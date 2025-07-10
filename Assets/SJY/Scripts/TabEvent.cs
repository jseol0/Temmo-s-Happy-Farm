using UnityEngine;
using DG.Tweening;
using Gpm.Ui;

public class TabEvent : MonoBehaviour
{
    private TabController tabController;
    public RectTransform tabRect;

    private void Start()
    {
        tabController = FindObjectOfType<TabController>();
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
        selected.Deselect();
    }
}
