using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Employees
{
    internal class Manager : Employee
    {
        public Manager(string name, double salary)
            : base(name, salary) { }

        public override double CalculateBonus()
        {
            return Salary * 0.20;
        }

    }
}
