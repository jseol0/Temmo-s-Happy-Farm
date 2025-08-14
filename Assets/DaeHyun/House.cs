using UnityEngine;

public class House : MonoBehaviour
{


    public Sprite CloseDoor;
    public Sprite OpenDoor;

    private SpriteRenderer spriteRenderer;
    private bool isOpen = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = CloseDoor;
    }

    void OnMouseDown() 
    {
        isOpen = !isOpen; 

        if (isOpen)
        {
            spriteRenderer.sprite = OpenDoor;
        }
        else
        {
            spriteRenderer.sprite = CloseDoor;
        }
    }
}
