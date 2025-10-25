using UnityEngine;

public class TractorController : MonoBehaviour
{
    InputController inputController = new InputController();
    private float horizontalInput;
    private float verticalInput;
    Vehicle tractor = new Vehicle("John Deere", 1000f, 1000f, 30f);

    private bool isBreaking;

    [SerializeField]private WheelCollider[] wheelColliders;
    [SerializeField]private Transform[] wheelTransforms;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        InputReceiver();
        motorControl();
        HandleColliderSteering();
        UpdateAllWheelPoses();
    }


    private void InputReceiver()
    {
        inputController.UpdateInputs();
        horizontalInput = inputController.GetHorizontalInput();
        verticalInput = inputController.GetVerticalInput();
        isBreaking = inputController.IsBreaking();
    }

    private void motorControl()
    {
        wheelColliders[0].motorTorque = verticalInput * tractor.horsepower;
        wheelColliders[1].motorTorque = verticalInput * tractor.horsepower;
        wheelColliders[2].motorTorque = verticalInput * tractor.horsepower;
        wheelColliders[3].motorTorque = verticalInput * tractor.horsepower;

        tractor.currentBrake = isBreaking ? tractor.brakePower : 0f;
        applyBraking();
    }

    private void applyBraking()
    {
        wheelColliders[0].brakeTorque = tractor.currentBrake;
        wheelColliders[1].brakeTorque = tractor.currentBrake;
        wheelColliders[2].brakeTorque = tractor.currentBrake;
        wheelColliders[3].brakeTorque = tractor.currentBrake;
    }


    private void HandleColliderSteering()
    {
        float currentSteeringAngle = tractor.maxSteeringAngle * horizontalInput;
        wheelColliders[0].steerAngle = currentSteeringAngle;
        wheelColliders[1].steerAngle = currentSteeringAngle;
    }

    public void UpdateWheelPoses(WheelCollider wheelCollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion quat;
        wheelCollider.GetWorldPose(out pos, out quat);
        wheelTransform.position = pos;
        wheelTransform.rotation = quat;
    }

    public void UpdateAllWheelPoses()
    {
        UpdateWheelPoses(wheelColliders[0], wheelTransforms[0]);
        UpdateWheelPoses(wheelColliders[1], wheelTransforms[1]);
        UpdateWheelPoses(wheelColliders[2], wheelTransforms[2]);
        UpdateWheelPoses(wheelColliders[3], wheelTransforms[3]);
    }


}
