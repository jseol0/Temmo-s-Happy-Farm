using UnityEngine;

/// 나무가 일정 시간마다 열매를 맺고, 수확 시 다시 타이머 초기화됨
public class Tree : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite noFruitSprite;
    public Sprite withFruitSprite;

    public bool hasFruit = false;

    void Start()
    {
        spriteRenderer.sprite = noFruitSprite;
        Invoke(nameof(GrowFruit), 10f); // 초기 5초 후 열매 맺음
    }

    void GrowFruit()
    {
        hasFruit = true;
        spriteRenderer.sprite = withFruitSprite;
        FarmManager.Instance.RegisterTreeWithFruit(this);
    }

    public void PickFruit()
    {
        hasFruit = false;
        spriteRenderer.sprite = noFruitSprite;
        FarmManager.Instance.UnregisterTree(this);

        Invoke(nameof(GrowFruit), 5f);
    }
}
