using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10dzz
{
    internal class Book : IPrintable
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public Book(string title, int year)
        {
            Title = title;
            Year = year;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Название: {Title} Год выпуска: {Year}");
        }
    }
}

