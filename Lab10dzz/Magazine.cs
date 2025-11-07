using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10dzz
{
    internal class Magazine : IPrintable
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public Magazine(string name, int year)
        {
            Name = name;
            Year = year;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Название: {Name} Год выпуска: {Year}");
        }
    }
}

