using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Person()
        {
            Name = "Не задано";
            Age = 0;
        }
        public Person(string Name) : this(Name, 0) { }        
        public Person(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
        }
        public virtual void Introduce()
        {
            Console.WriteLine($"Имя: {Name}\nВозраст: {Age}");
        }
    }
}
