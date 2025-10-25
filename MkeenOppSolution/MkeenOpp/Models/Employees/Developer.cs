using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Employees
{
    internal class Developer : Employee
    {
        public Developer(string name, double salary)
            : base(name, salary){ }

        public override double CalculateBonus()
        {
            return Salary * 0.15;
        }
    }
}
