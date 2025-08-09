using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PriorityItemUI : MonoBehaviour
{
    public TMP_Text orderText;
    public TMP_Text labelText;
    public Button upButton;
    public Button downButton;

    public TaskGroup taskGroup; // 에디터에서 직접 지정
    private PriorityPanelController controller;

    public void Init(PriorityPanelController mgr)
    {
        controller = mgr;
        upButton.onClick.AddListener(() => controller.MoveItem(this, -1));
        downButton.onClick.AddListener(() => controller.MoveItem(this, 1));
    }

    public void SetOrderText(int order)
    {
        if (orderText != null)
            orderText.text = $"{order}";
    }

    public void SetLabelText(string label)
    {
        if (labelText != null)
            labelText.text = label;
    }
}
