using System;

namespace Assignment_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Toyota");
            Motorcycle bike = new Motorcycle("Honda");

            car.Start();
            car.Stop();
            Console.WriteLine("Car Fuel: " + car.CalculateFuelConsumption(100));

            Console.WriteLine("----------------");

            bike.Start();
            bike.Stop();
            Console.WriteLine("Bike Fuel: " + bike.CalculateFuelConsumption(100));
        }
    }
}