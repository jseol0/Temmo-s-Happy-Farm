using UnityEngine;

public class ItemBubbleController : MonoBehaviour
{
    // 애니메이션 지속 시간을 직접 입력할 변수 추가
    [Header("Animation Settings")]
    public float appearAnimationDuration = 0.4f; // Appear 애니메이션 시간 (직접 설정)


    // 인스펙터에서 할당
    // Animator는 이 스크립트와 같은 오브젝트에 있으므로, GetComponent로 가져옵니다.
    [SerializeField] private Animator backgroundAnimator;
    [SerializeField] private SpriteRenderer itemIconSpriteRenderer;


    private void Awake()
    {
        // 초기 상태는 비활성화
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 아이템 스프라이트를 설정하고, 말풍선 생성 애니메이션을 재생합니다.
    /// </summary>
    /// <param name="itemSprite">표시할 아이템의 스프라이트</param>
    public void ShowItemIcon(Sprite itemSprite)
    {
        // 아이템 아이콘 스프라이트 설정
        itemIconSpriteRenderer.sprite = itemSprite;

        // 아이템 아이콘은 일단 비활성화 (말풍선 애니메이션이 끝난 후 띄울 것)
        itemIconSpriteRenderer.enabled = false;

        // 말풍선 생성 애니메이션 재생
        gameObject.SetActive(true);
        backgroundAnimator.SetTrigger("Appear");

        // 애니메이션 시간 후에 아이콘을 활성화하도록 Invoke 호출
        Invoke(nameof(EnableItemIcon), appearAnimationDuration);
    }

    /// <summary>
    /// 말풍선 사라지는 애니메이션을 재생하고, 애니메이션이 끝나면 비활성화합니다.
    /// </summary>
    public void HideItemIcon()
    {
        // 아이템 아이콘은 0.3초 후에 비활성화하도록 설정
        Invoke(nameof(DisableItemIcon), 0.3f);

        // 말풍선 사라지는 애니메이션 재생
        backgroundAnimator.SetTrigger("Disappear");

        // 애니메이션 길이에 맞춰 일정 시간 후 UI 비활성화
        // 이 예시에서는 1초로 설정. 애니메이션 길이에 맞게 조정하세요.
        Invoke(nameof(DisableGameObject), 0.65f);
    }

    private void DisableGameObject()
    {
        gameObject.SetActive(false);
    }

    private void EnableItemIcon()
    {
        itemIconSpriteRenderer.enabled = true;
    }

    private void DisableItemIcon()
    {
        itemIconSpriteRenderer.enabled = false;
    }
}