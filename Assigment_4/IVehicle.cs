using System;

namespace Assignment_4
{
    public interface IVehicle
    {
        void Start();
        void Stop();
        double CalculateFuelConsumption(double distance);
    }
}