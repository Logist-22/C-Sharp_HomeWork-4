using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Vehicle
    {
        public int MaxSpeed { get; set; }

        public Vehicle() { MaxSpeed = 0; }
        public Vehicle(int MaxSpeed)
        {
            this.MaxSpeed=MaxSpeed;
        }

        public override string ToString()
        {
            return $"Максимальная скорость: {MaxSpeed} км/ч";
        }






    }
}
