using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarAndMotorcycle
{
    public class Car : Vehicle
    {
        public override void CalculateEfficiency()
        {
           double distance = 10 / FuelConsumption;
            Console.WriteLine($"Bilen {Name} kan köra {distance} mil på 10 liter bränsle.");
        }
    }
}
