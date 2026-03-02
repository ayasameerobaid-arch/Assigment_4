using System;

namespace Assignment_4
{
    public abstract class VehicleBase : IVehicle
    {
        public string Brand { get; set; }

        public VehicleBase(string brand)
        {
            Brand = brand;
        }

        public void Log(string message)
        {
            Console.WriteLine("[LOG] " + message);
        }

        public virtual void Start()
        {
            Console.WriteLine($"{Brand} is starting...");
        }

        public abstract void Stop();

        public virtual double CalculateFuelConsumption(double distance)
        {
            return distance * 0.1;
        }
    }
}