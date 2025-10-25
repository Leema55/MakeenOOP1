using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.Books
{
    internal class Book
    {
       private string title;
       private string Author { get; set; }
       private int Year { get; set; }
       private long ISBN { get; set; }


        public Book(string title, string author, int year, int iSBN)
        {
            this.title = title;
            Author = author;
            Year = year;
            ISBN = iSBN;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Title: {title}, Author: {Author}, Year: {Year}, ISBN: {ISBN}");
        }
    }

}
