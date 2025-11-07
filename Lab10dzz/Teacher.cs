using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10dzz
{
    internal class Teacher: IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Faculty { get; set; }
        public Teacher(string name, int age, string faculty)
        {
            Name = name;
            Age = age;
            Faculty = faculty;
        }
        public void GetDescription()
        {
            Console.WriteLine($"Имя: {Name}Возраст: {Age} Кафедра: {Faculty}");
        }
    }
}
