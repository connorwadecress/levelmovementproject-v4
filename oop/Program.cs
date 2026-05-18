using System;

class Program
{
    static void Main()
    {
	//Encasulation

	Console.WriteLine("Encapsulation");
	Vehicle v = new Vehicle();

	v.SetMake("Toyota");
	v.SetPrice(450000);
	v.Display();

        //Inheritance

	Console.WriteLine("Inheritance");
	Car c = new Car();
	c.SetMake("Volvo");
	c.Drive();
	c.Hoot();

        //Polymorphism
	Console.WriteLine("Polymorphism");

	HireVehicle h = new HireVehicle();
	h.SetMake("Nissan");

	BuyVehicle b = new BuyVehicle();
	b.SetMake("BMW");

	h.GetInfo();
	b.GetInfo();
	

        // 4. Abstraction
 	Console.WriteLine("Abstraction");

	RentVehicle r = new RentVehicle();
	r.GetInfo();
	r.Drive();
    }
}