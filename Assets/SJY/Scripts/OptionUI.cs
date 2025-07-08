using UnityEngine;
//using static UnityEngine.Rendering.DebugUI;

public class OptionUI : MonoBehaviour
{
    public GameObject panel;

    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape key pressed, toggling panel visibility.");
            if (panel.activeSelf)
                panel.SetActive(false);
            else
                panel.SetActive(true);
        }
    }

    public void GameExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
