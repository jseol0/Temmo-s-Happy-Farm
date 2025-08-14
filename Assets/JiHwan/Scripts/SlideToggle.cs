using UnityEngine;
using UnityEngine.UI;

public class SlideToggle : MonoBehaviour
{
    public RectTransform handle;   // 핸들
    public RectTransform fill;     // Fill 객체 (Image)
    public float slideDuration = 0.2f;

    private bool isOn = false;
    private Vector2 handleOnPos;
    private Vector2 handleOffPos;
    private float backgroundWidth;

    void Start()
    {
        RectTransform bg = GetComponent<RectTransform>();
        backgroundWidth = bg.rect.width;

        // 핸들 시작/끝 위치 계산
        float margin = 13.5f;
        float halfWidth = backgroundWidth / 2 - handle.rect.width / 2 + margin;
        handleOffPos = new Vector2(-halfWidth, 0);
        handleOnPos = new Vector2(halfWidth, 0);

        handle.anchoredPosition = handleOffPos;
        UpdateFill();
    }

    public void Toggle()
    {
        isOn = !isOn;
        StopAllCoroutines();
        StartCoroutine(SlideHandle(isOn ? handleOnPos : handleOffPos));
    }

    private System.Collections.IEnumerator SlideHandle(Vector2 targetPos)
    {
        Vector2 startPos = handle.anchoredPosition;
        float time = 0f;

        while (time < slideDuration)
        {
            time += Time.deltaTime;
            float t = time / slideDuration;

            // 핸들 이동
            handle.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);

            // Fill 업데이트
            UpdateFill();

            yield return null;
        }

        handle.anchoredPosition = targetPos;
        UpdateFill();
    }

    private void UpdateFill()
    {
        // 0~1 비율 계산 (핸들이 왼쪽일 때 0, 오른쪽일 때 1)
        float ratio = Mathf.InverseLerp(handleOffPos.x, handleOnPos.x, handle.anchoredPosition.x);

        // Fill 크기 변경
        fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ratio * backgroundWidth);
    }
}
