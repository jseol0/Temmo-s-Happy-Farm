using UnityEngine;

/// 동물 물통 상태 관리 클래스 (시간에 따라 증발 → Task 생성)
public class WaterTrough : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite fullSprite;
    public Sprite halfSprite;
    public Sprite emptySprite;

    public enum TroughState { Full, Half, Empty }
    public TroughState state = TroughState.Full;

    public float stateChangeInterval = 15f;

    void Start()
    {
        spriteRenderer.sprite = fullSprite;
        InvokeRepeating(nameof(Decay), stateChangeInterval, stateChangeInterval);
    }

    void Decay()
    {
        if (state == TroughState.Full)
        {
            state = TroughState.Half;
            spriteRenderer.sprite = halfSprite;
        }
        else if (state == TroughState.Half)
        {
            state = TroughState.Empty;
            spriteRenderer.sprite = emptySprite;

            TaskManager.Instance.AddTask(new Task(TaskType.FillTrough, transform.position, gameObject));

        }
    }

    public bool IsEmpty() => state == TroughState.Empty;

    public void Refill()
    {
        state = TroughState.Full;
        spriteRenderer.sprite = fullSprite;
    }

    public bool NeedsWater() => state == TroughState.Empty;
}
