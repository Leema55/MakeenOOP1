using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Animals
{
    internal class Cow : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("The Cow is Mooeing");
        }
       
        
    }
}
