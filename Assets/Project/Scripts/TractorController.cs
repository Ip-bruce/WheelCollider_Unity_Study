using UnityEngine;

public class TractorController : MonoBehaviour
{
    //InputController inputController = new InputController();
    private float horizontalInput;
    private float verticalInput;
    [SerializeField] private VehicleData tractorData;
    private bool isBreaking;
    private float currentBrake;
    [SerializeField]private WheelCollider[] wheelColliders;
    [SerializeField]private Transform[] wheelTransforms;
    // Update is called once per frame
    void Update()
    {
        motorControl();
        HandleColliderSteering();
        UpdateAllWheelPoses();
    }

    private void OnEnable()
    {
        InputController.OnVerticalInput += SetVerticalInput;
        InputController.OnHorizontalInput += SetHorizontalInput;
        InputController.OnBreakInput += SetBrakeInput;
    }
    private void OnDisable()
    {
        InputController.OnVerticalInput -= SetVerticalInput;
        InputController.OnHorizontalInput -= SetHorizontalInput;
        InputController.OnBreakInput -= SetBrakeInput;
    }

    private void SetVerticalInput(float vInput)
    {
        verticalInput = vInput;
    }
    private void SetHorizontalInput(float hInput)
    {
        horizontalInput = hInput;
    }
    private void SetBrakeInput(bool bInput)
    {
        isBreaking = bInput;
    }


    private void motorControl()
    {
        wheelColliders[0].motorTorque = verticalInput * tractorData.horsepower;
        wheelColliders[1].motorTorque = verticalInput * tractorData.horsepower;
        wheelColliders[2].motorTorque = verticalInput * tractorData.horsepower;
        wheelColliders[3].motorTorque = verticalInput * tractorData.horsepower;

        currentBrake = isBreaking ? tractorData.brakePower : 0f;
        applyBraking();
    }
    private void applyBraking()
    {
        wheelColliders[0].brakeTorque = currentBrake;
        wheelColliders[1].brakeTorque = currentBrake;
        wheelColliders[2].brakeTorque = currentBrake;
        wheelColliders[3].brakeTorque = currentBrake;
    }
    private void HandleColliderSteering()
    {
        float currentSteeringAngle = tractorData.maxSteeringAngle * horizontalInput;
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
