using System;

namespace Assignment_4
{
    public class Motorcycle : VehicleBase
    {
        public Motorcycle(string brand) : base(brand)
        {
        }

        public override void Stop()
        {
            Console.WriteLine($"{Brand} motorcycle stopped.");
        }
    }
}