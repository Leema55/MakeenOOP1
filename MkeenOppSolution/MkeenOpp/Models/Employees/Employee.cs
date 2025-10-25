using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Employees
{
    internal class Employee
    {

        public string Name;
        public double Salary;

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary < 0 ? 0 : salary;  
        }

        public virtual double CalculateBonus() {
            return Salary * 0.10;
        }
    }
}
