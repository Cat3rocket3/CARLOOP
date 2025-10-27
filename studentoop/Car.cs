using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studentoop
{
    internal class Car
    {
        private string brand;
        private double fuel;
        private double speed;

        public string Brand
        {
            get { return brand; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Brand cannot be null.");
                }
                brand = value;
            }
        }
        public double Fuel
        {
            get { return fuel; }
            set
            {
                if (value < 0 || value > 60)
                {
                    {
                        throw new ArgumentOutOfRangeException("Fuel must be between 0L and 60L.");
                    }
                      
                }
                fuel = value;
            }
        }
        
        public double Speed
        {
            get { return speed; }
            set
            {
                if (value < 0 || value > 300)
                {
                    throw new ArgumentException("Speed must be between 0 and 300");
                }
                speed = value;
            }

        }

        public Car(string Brand, int Fuel, double Speed)
        {
            this.Brand = Brand;
            this.Fuel = Fuel;
            this.Speed = Speed;
        }

        public override string ToString()
        {
            return $"Brand: {Brand}\nFuel: {Fuel}L\nSpeed: {Speed} km/h";
        }

    }
}
