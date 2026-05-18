using System;

abstract class AbstractVehicle //incomplete by itself
//abstract class defines what a vehicle must be able to do
{
    public abstract void GetInfo();

    public void Drive()
    {
        Console.WriteLine("Driving...");
    }
}

class RentVehicle : AbstractVehicle //must use override because it is completing the abstract method
// child class provides the actual details.
{
    public override void GetInfo()
    {
        Console.WriteLine("Available to rent at R12000/month");
    }
}