using System;

class BuyVehicle : Vehicle
{
    public override void GetInfo()
    {
        Console.WriteLine(GetMake() + " is available to buy");
    }
}