using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Developer: Employee
    {
        private int bonus = 20;
        
        public Developer(string Name, int Salary) : base(Name, Salary) 
        {
            Post = "Разработчик";
        }

        public override int CalculateBonus()
        {            
            return Salary*bonus/100;
        }        
    }
}
