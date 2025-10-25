using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.VehicleHierarchy
{
    internal class Truck : Vehicle
    {
        public int LoadCapacity;

        public Truck(string make, string model, int year, int loadCapacity)
            : base(make, model, year)
        {
            LoadCapacity = loadCapacity;
        }

        public void DisplayTruckInfo()
        {
            Console.WriteLine($"Truck: {Make} {Model} ({Year}) Load Capacity: {LoadCapacity} kg");
        }
    }
}