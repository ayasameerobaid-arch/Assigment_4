using System;

namespace Assignment_4
{
    public class Car : VehicleBase
    {
        public Car(string brand) : base(brand)
        {
        }

        public override void Stop()
        {
            Console.WriteLine($"{Brand} car stopped.");
        }

        public override double CalculateFuelConsumption(double distance)
        {
            double baseFuel = base.CalculateFuelConsumption(distance);
            return baseFuel * 1.10; // +10%
        }
    }
}