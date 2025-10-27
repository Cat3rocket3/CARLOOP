using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studentoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string brand="";
            int fuel;
            int speed;

            Console.Write("Enter brand: ");
            brand = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(brand))
            {
                Console.WriteLine("Brand cannot be empty. Try again:");
                Console.Write("Enter brand: ");
                brand = Console.ReadLine();
            }

          
            while (true)
            {
                Console.Write("Enter fuel: ");
                string gorivo= Console.ReadLine();
                if (int.TryParse(gorivo, out fuel) && fuel >= 0 && fuel <= 60)
                {
                    break; 
                }
                Console.WriteLine("Invalid input! Fuel must be a number between 0L and 60L.");
            }

            while (true)
            {
                Console.Write("Enter speed: ");
                string skorost = Console.ReadLine();

        
                if (int.TryParse(skorost, out speed) && speed >= 0 && speed <= 300)
                {
                    break;
                }

                Console.WriteLine("Invalid input! Speed must be a number between 0 km/h and 300 km/h. Try again:");
            }

            try
            {
                Car car1 = new Car(brand, fuel, speed);
                Console.WriteLine("The car is created");
                Console.WriteLine(car1.ToString());
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

           
        }
    }
}
