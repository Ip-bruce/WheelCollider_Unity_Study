using UnityEngine;

public class Vehicle
{

    public string model;
    public float horsepower = 150f;
    public float brakePower = 1000f;
    public float maxSteeringAngle = 30f;
    public float currentBrake;
    public Vehicle(string model, float horsepower, float brakePower, float maxSteeringAngle)
    {
        this.model = model;
        this.horsepower = horsepower;
        this.brakePower = brakePower;
        this.maxSteeringAngle = maxSteeringAngle;
    }

    
    public void Print()
    {
        Debug.Log("Model: " + model + ", Horsepower: " + horsepower);
    }

}
