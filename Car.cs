using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_4
{
    internal class Car: Vehicle
    {
        public string Brand {  get; set; }

        public Car (string Brand, int MaxSpeed):base (MaxSpeed)
        {
            this.Brand = Brand;
        }

        public override string ToString()
        {          
            return $"Автомабиль марки: {Brand}\nМаксимальная скорость: {MaxSpeed} км/ч";
        }
    }
}
