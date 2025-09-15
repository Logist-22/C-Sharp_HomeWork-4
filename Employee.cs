using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Employee
    {
        public string Name { get; set; }
        public int Salary { get; set; }
        protected string Post { get; set; }

        public Employee()
        {
            Name = "Не задано";
            Salary = 0;
            Post = "Не задано";
        }
        public Employee(string Name, int Salary) 
        { 
            this.Name = Name;
            this.Salary = Salary;
            Post = "Не задано";
        }

        public virtual int CalculateBonus()
        {
            return 0;
        }

        public override string ToString()        
        {
            return $"Должность: {Post}\nСотрудник: { Name}\nОклад: { Salary}\nБонус: { CalculateBonus()}\nИтоговая ЗП: { CalculateBonus() + Salary}\n";                
        }
    }
}
