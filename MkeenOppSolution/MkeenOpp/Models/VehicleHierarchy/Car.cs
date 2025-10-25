using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.VehicleHierarchy
{
    internal class Car : Vehicle
    {
        public int NumberOfDoors;

        public Car(string make, string model, int year, int numberOfDoors)
            : base(make, model, year)
        {
            NumberOfDoors = numberOfDoors;
        }

        public void DisplayCarInfo()
        {
            Console.WriteLine($"Car: {Make} {Model} ({Year}) - Doors: {NumberOfDoors}");
        }
    }
}
