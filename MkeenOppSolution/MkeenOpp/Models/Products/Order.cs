using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Products
{
    internal class Order
    {
        public Product[] Products; // مصفوفة عشان نخزن المنتجات
        private int count;         // عدد المنتجات الي بنضيفهابنخززنهن هنا 

        // عدد المنتجات
        public void AddProduct(Product product)
        {
            if (count < Products.Length)
            {
                Products[count] = product;
                count++;
            }
            else
            {
                Console.WriteLine("order is full.");
            }
        }

        // ميثود لحساب المجموع الكلي للطلب
        public double CalculateOrderTotal()
        {
            double total = 0;  // البداية من صفر
            for (int i = 0; i < count; i++) // تكرار على جميع المنتجات 
            {
                total += Products[i].CalculateTotal(); // استخدام ميثود Product لحساب سعر كل منتج
            }
            return total; //  المجموع 
        }

        public void PrintOrder()
        {
            Console.WriteLine("Order Details:");           
            for (int i = 0; i < count; i++)    
            {
                Products[i].DisplayInfo();                
            }
            Console.WriteLine($"Total Order Cost: {CalculateOrderTotal()}"); //  المجموع 
        }



    }
}

