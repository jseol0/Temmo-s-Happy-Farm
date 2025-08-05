using UnityEngine;

public class Tree : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite noFruitSprite;
    public Sprite withFruitSprite;

    public bool hasFruit = false;

    void Start()
    {
        spriteRenderer.sprite = noFruitSprite;
        Invoke(nameof(GrowFruit), 5f); // 5초 뒤에 열매가 달림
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
        Debug.Log($"[Tree] {name} → 열매 수확됨");
        Invoke(nameof(GrowFruit), 5f);
    }
}
