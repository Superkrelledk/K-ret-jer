using System;

namespace Køretøjer
{
    // Klasse for cykler, der arver fra Vehicle
    public class Bicycle : Vehicle
    {
        // Ekstra egenskab
        public bool HasBell { get; set; }

        // Konstruktør
        public Bicycle(string brand, int maxSpeed, bool hasBell) : base(brand, maxSpeed)
        {
            HasBell = hasBell;
        }

        public override void Drive()
        {
            System.Console.WriteLine("The bicycle is pedaling");
            System.Console.WriteLine($"Has bell: {HasBell}");
        }
    }
}
