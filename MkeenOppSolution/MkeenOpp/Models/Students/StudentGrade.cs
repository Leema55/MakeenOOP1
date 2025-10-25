using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Students
{
    internal class StudentGrade
    {
        private string studentName { get; set; }
        private int studentId { get; set; }
        public List <int> Grades { get; set; }

        public StudentGrade(string studentName, int studentId, int[] grades)
        {
            this.studentName = studentName;
            this.studentId = studentId;
            Grades = new List<int> ();
        }


        public void AddGrade(int grade)
        {
            Grades.Add(grade);


        }

        public double CalculateAverage()
        {
            if (Grades.Count == 0) return 0;

            double sum = 0;

            foreach (int grade in Grades)
                sum += grade;

            return sum / Grades.Count;


        }

        public void PrintStudentReport()
        {
            Console.WriteLine($"Student Name: {studentName}, Student ID: {studentId}, Average Grade: {CalculateAverage()}");
        }


    }
}
