using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Student:Person
    {
        private int Grade;
        public Student(string Name, int Age, int Grade): base (Name, Age)
        {           
            this.Grade = Grade;
        }

        public override void Introduce()
        {
            base.Introduce();
            Console.WriteLine($"Оценка: {Grade}"); 
        }
    }
}
