using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;

namespace CarAndMotorcycle
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Vehicle myCar = new Car { Name = "Mazda", FuelConsumption = 0.8 };
           Vehicle myBike = new Motorcycle { Name = "Honda", FuelConsumption = 0.5 };

              myCar.CalculateEfficiency();
              myBike.CalculateEfficiency();

        }
    }
}


//Skapa en Console Application.
//Skapa en basklass Vehicle med:
//Egenskaper: Name, FuelConsumption(liter per mil)
//En virtuell metod CalculateEfficiency() – som skriver ut hur långt fordonet kommer på 10 liter bränsle
//Skapa två subklasser, t.ex. Car och Motorcycle, som ärver från Vehicle.
//I varje subklass, skriv över metoden CalculateEfficiency() (använd override) för att ge ett unikt meddelande beroende på fordonstyp.
//I Program.cs:
//Skapa ett objekt av Car
//Skapa ett objekt av Motorcycle
//Anropa CalculateEfficiency() på båda objekten, men via Vehicle-typ om möjligt

 //🧠 Exempel på polymorfism: 
//Vehicle myCar = new Car();
//Vehicle myBike = new Motorcycle();

//myCar.CalculateEfficiency();
//myBike.CalculateEfficiency();
//Även om båda är av typen Vehicle, kommer rätt version av metoden att köras – det är polymorfism. 

