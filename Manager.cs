using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Manager:Employee
    {
        private int bonus = 10000;
        
        public Manager(string Name, int Salary): base(Name, Salary) 
        {
            Post = "Менеджер";
        }

        public override int CalculateBonus()
        {            
            return bonus;
        }
    }
}
