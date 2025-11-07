using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10dzz
{
    internal class Student: IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }
        public Student(string name, int age, string group)
        {
            Name = name;
            Age = age;
            Group = group;
        }
        public void GetDescription()
        {
            Console.WriteLine($"Имя: {Name} Возраст: {Age} Группа: {Group}");
        }
    }

}

