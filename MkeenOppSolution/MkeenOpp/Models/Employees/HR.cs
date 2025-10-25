using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Employees
{
    internal class HR
    {
        public void printBonuses(List<Employee> employees)
        {
            foreach (var E in employees)
            {
                Console.WriteLine($"{E.Name} bonus : {E.CalculateBonus()}");
            }
        }
    }
}
