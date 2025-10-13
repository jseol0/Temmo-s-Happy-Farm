using UnityEngine;

public class TimeScaleController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            Time.timeScale = 1;

        if (Input.GetKeyDown(KeyCode.KeypadPlus))
            Time.timeScale +=5;
        if (Input.GetKeyDown(KeyCode.KeypadMinus))
            Time.timeScale = Mathf.Max(Time.timeScale- 5 , 1);
    }
}
