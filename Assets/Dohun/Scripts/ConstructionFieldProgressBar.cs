using UnityEngine;

public class ConstructionFieldProgressBar : MonoBehaviour
{
    [SerializeField] private Transform bar;

    public void SetBarScale(float scale)
    {
        Vector2 vec = new Vector2(scale, 1);
        bar.localScale = vec;
    }
}
