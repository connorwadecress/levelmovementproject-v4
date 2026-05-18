using System;

class Vehicle
{
    private string make;
    private double price;

    // setter methods
	public void SetMake(string make)
	{
    		this.make = make;
	}

	public void SetPrice(double price)
	{
    		this.price = price;
	}

    // getter methods
	public string GetMake()
	{
    		return make;
	}

	public double GetPrice()
	{
    		return price;
	}

    // display method
	public void Display()
	{
    		Console.WriteLine(make + " | R" + price);
	}

    // drive method
	public void Drive()
	{
    		Console.WriteLine(make + " is driving");
	}

	public virtual void GetInfo()
	{
    		Console.WriteLine(make + " is a general vehicle");
	}

}

