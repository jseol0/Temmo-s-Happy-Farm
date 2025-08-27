using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    public AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        // 매 프레임 왼쪽 마우스 버튼 다운 체크
        if (Input.GetMouseButtonDown(0))
        {
            PlayClick();
        }
    }

    public void PlayClick()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
