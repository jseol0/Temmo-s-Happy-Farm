// OpacitySliderBinder.cs
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class OpacitySliderBinder : MonoBehaviour
{
    public WindowOpacityController controller;
    public bool applyOnStart = true;
    [Range(0f, 1f)] public float startValue = 1f;

    Slider _slider;

    void Awake()
    {
        _slider = GetComponent<Slider>();
        if (!controller) controller = FindObjectOfType<WindowOpacityController>();

        _slider.minValue = 0f;
        _slider.maxValue = 1f;
    }

    void OnEnable()
    {
        _slider.onValueChanged.AddListener(OnChanged);

        if (applyOnStart)
        {
            _slider.SetValueWithoutNotify(startValue);
            if (controller) controller.SetOpacity(startValue);
        }
    }

    void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(OnChanged);
    }

    void OnChanged(float v)
    {
        if (controller) controller.SetOpacity(v);
    }
}
