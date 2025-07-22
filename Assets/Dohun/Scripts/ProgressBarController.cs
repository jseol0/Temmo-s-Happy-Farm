using UnityEngine;

public class ProgressBarController : MonoBehaviour
{
    [SerializeField] private Transform bar;

    public void SetBarScale(float scale)
    {
        Vector2 vec = new Vector2(scale, 1);
        bar.localScale = vec;
    }

    /// <summary>
    /// 바를 초기화면서 on,off
    /// </summary>
    /// <param name="on"></param>
    public void SetBar(bool on)
    {
        bar.localScale = Vector3.zero;
        gameObject.SetActive(on);
    }
}
