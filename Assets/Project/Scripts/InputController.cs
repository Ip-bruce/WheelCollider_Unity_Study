using UnityEngine;

public class InputController
{
    private float horizontalInput;
    private float verticalInput;
    private bool isBreaking;

    public void UpdateInputs()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        isBreaking = Input.GetKey(KeyCode.Space) || Input.GetButton("Fire1"); ;
    }    

    public float GetHorizontalInput()
    {
        Debug.Log("Horizontal Input: " + horizontalInput);
        return horizontalInput;
    }

    public float GetVerticalInput()
    {
        Debug.Log("Vertical Input: " + verticalInput);
        return verticalInput;
    }

    public bool IsBreaking()
    {
        return isBreaking;
    }
}
