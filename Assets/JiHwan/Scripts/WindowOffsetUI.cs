using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WindowOffsetUI : MonoBehaviour
{
    public TMP_InputField xInput;
    public TMP_InputField yInput;
    public BorderlessWindowManager windowManager;

    void Update()
    {
        windowManager.MoveWindowWithOffset(
            int.TryParse(xInput.text, out int x) ? x : 0,
            int.TryParse(yInput.text, out int y) ? y : 0
        );
    }
}
