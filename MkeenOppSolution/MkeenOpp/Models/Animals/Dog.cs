using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Animals
{
    internal class Dog : Animal
    {

        public override void MakeSound()
        {
            Console.WriteLine("The Dog is woofing");
        }
        
    }
}
