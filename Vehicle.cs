using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarAndMotorcycle
{
    public class Vehicle
    {
        public string Name;
        public double FuelConsumption; // liter per mil

        public virtual void CalculateEfficiency()
        {
            double distance = 10 / FuelConsumption; // Hur långt fordonet kommer på 10 liter bränsle
        }
    }
}




//CalculateEfficiency() – som skriver ut hur långt fordonet kommer på 10 liter bränsle
