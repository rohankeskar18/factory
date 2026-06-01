using System;

// Product Interface
interface IVehicle
{
    void Drive();
}

// Concrete Products
class Car : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Driving a Car");
    }
}

class Bike : IVehicle
{
    public void Drive()
    {
        Console.WriteLine("Riding a Bike");
    }
}

// Factory Class
class VehicleFactory
{
    public static IVehicle GetVehicle(string type)
    {
        switch (type.ToLower())
        {
            case "car":
                return new Car();

            case "bike":
                return new Bike();

            default:
                throw new ArgumentException("Invalid vehicle type");
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        IVehicle vehicle1 = VehicleFactory.GetVehicle("car");
        vehicle1.Drive();

        IVehicle vehicle2 = VehicleFactory.GetVehicle("bike");
        vehicle2.Drive();
    }
}