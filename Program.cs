using System;
using System.Collections.Generic;

namespace Køretøjer
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota", 200, 4),
                new Car("BMW", 250, 2),
                new Bicycle("Scott", 40, true),
                new Bicycle("BMX", 35, false)
            };

            System.Console.WriteLine("Køretøjer i gang\n");
            foreach (Vehicle vehicle in vehicles)
            {
                System.Console.WriteLine($"Brand: {vehicle.Brand}, MaxSpeed: {vehicle.MaxSpeed} km/h");
                vehicle.Drive();
                System.Console.WriteLine();
            }
        }
    }
}
