using System;

class Car : Vehicle //inheritiance
// do not need to rewrite the make, price, display or drive logic
// only add the extra behavior that belongs to a car
{
	public void Hoot()
	{
		Console.WriteLine(GetMake() + " Hooooot!");
	}
}