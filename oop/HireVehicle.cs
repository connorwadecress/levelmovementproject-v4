using System;

class HireVehicle : Vehicle
{
    public override void GetInfo()
    {
        Console.WriteLine(GetMake() + " is available to hire");
    }
}