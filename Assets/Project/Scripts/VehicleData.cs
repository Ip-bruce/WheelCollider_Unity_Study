using UnityEngine;

[CreateAssetMenu(fileName = "VehicleData", menuName = "Scriptable Objects/VehicleData")]
public class VehicleData : ScriptableObject
{
    public string model;   
    public float horsepower = 1000f;
    public float brakePower = 1000f;
    public float maxSteeringAngle = 30f;

    public float currentBrake;
}
