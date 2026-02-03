using System;

namespace Køretøjer
{
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string brand, int maxSpeed, int numberOfDoors) : base(brand, maxSpeed)
        {
            NumberOfDoors = numberOfDoors;
        }

        public override void Drive()
        {
            System.Console.WriteLine("The car is driving");
        }
    }
}
