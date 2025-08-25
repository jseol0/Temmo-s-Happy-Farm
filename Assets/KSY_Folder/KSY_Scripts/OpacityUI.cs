// OpacitySliderBinder.cs
#if UNITY_STANDALONE_WIN
using UnityEngine;
using UnityEngine.UI;

public class OpacitySliderBinder : MonoBehaviour
{
    public WindowOpacityController controller;
    public Slider slider;

    void Awake()
    {
        if (!controller) controller = FindObjectOfType<WindowOpacityController>();
        if (!slider) slider = GetComponent<Slider>();
        slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;
        slider.onValueChanged.AddListener(v => controller.SetOpacity(v));
    }
}
#endif
