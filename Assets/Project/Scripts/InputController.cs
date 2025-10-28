using UnityEngine;
using System;

public class InputController: MonoBehaviour
{

    public static event Action<float> OnVerticalInput;
    public static event Action<float> OnHorizontalInput;
    public static event Action<bool> OnBreakInput;

    void Update()
    {
        float vInput = Input.GetAxis("Vertical");
        float hInput = Input.GetAxis("Horizontal");
        bool bInput = Input.GetKey(KeyCode.Space) || Input.GetButton("Fire1");

        OnVerticalInput?.Invoke(vInput);
        OnHorizontalInput?.Invoke(hInput);
        OnBreakInput?.Invoke(bInput);
    }
   
}
