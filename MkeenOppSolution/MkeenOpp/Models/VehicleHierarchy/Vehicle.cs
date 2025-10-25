using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.VehicleHierarchy
{
    internal abstract class Vehicle
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        
        public Vehicle(string make, string model, int year)
        {
            this.Make = make;
            this.Model = model;
            this.Year = year;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Make in {Make}, with Model: {Model},in Year: {Year}");
        }
    }
}