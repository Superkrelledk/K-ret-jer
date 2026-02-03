using System;

namespace Køretøjer
{

    public class Vehicle
    {
        public string Brand { get; set; }
        public int MaxSpeed { get; set; }

        public Vehicle(string brand, int maxSpeed)
        {
            Brand = brand;
            MaxSpeed = maxSpeed;
        }

        public virtual void Drive()
        {
            System.Console.WriteLine("The vehicle is moving");
        }
    }
}