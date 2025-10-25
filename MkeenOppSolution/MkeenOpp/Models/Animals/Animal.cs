using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Animals
{
    internal abstract class Animal
    {
        public string Name { get; set; }
        public string type { get; set; }
        public string Gender { get; set; }
        public string Description { get; set; }

        public abstract void MakeSound(); //ما نحط بدي اذا كتبنا ابستراكت
       
    }
}
