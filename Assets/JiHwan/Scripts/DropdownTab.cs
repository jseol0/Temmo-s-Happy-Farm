using UnityEngine;
using DG.Tweening;
using UnityEngine.UI; // DOTween 사용 시

public class DropdownTab : MonoBehaviour
{
    public RectTransform tabRect;         // 탭 전체 RectTransform
    public RectTransform contentRect;     // 내용 영역 RectTransform
    public Button toggleButton;    // 토글 버튼

    //test
    public Image toggleButtonImage;

    private bool isOpen = false;
    private float closedHeight = 80f;     // 닫힌 상태의 높이
    private float openHeight = 160f;      // 펼친 상태의 높이

    public void ToggleDropdown()
    {
        isOpen = !isOpen;
        float targetHeight = isOpen ? openHeight : closedHeight;

        tabRect.sizeDelta = new Vector2(tabRect.sizeDelta.x, targetHeight);
        contentRect.anchorMin = new Vector2(0f, isOpen ? 0.5f : 0f);
    }
    public void ToggleBtnImage()
    {
        float targetRotation = isOpen ? -90f : 0f;
        //toggleButton.transform.DORotate(new Vector3(0f, 0f, targetRotation), 0.2f)
        //    .SetEase(Ease.OutQuad);

        toggleButtonImage.transform.DORotate(new Vector3(0f, 0f, targetRotation), 0.2f)
            .SetEase(Ease.OutQuad);
    }
}