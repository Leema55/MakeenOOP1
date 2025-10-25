using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Products
{
    internal class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public double Quantity { get; set; }


        public Product()
        {
            Name = " ";
            Price = 0;
            Quantity = 0;
        }
        public Product(string name, double price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public double CalculateTotal()
        {
            return (double)(Price * (double)Quantity);
        }

        public double CalculateTotal(double price, int quantity)
        {
            return price * quantity;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Product: {Name}, Price: {Price}, Quantity: {Quantity}, Total: {CalculateTotal()}");
        }
    }
}
