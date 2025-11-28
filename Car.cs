using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Car
    {
        public string Brand;
        public string Model;
        public int Year;

        public Car() { }

        public Car(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }
        public void Start()
        {
            Console.WriteLine($"{Brand} {Model} is starting...");
        }
        public void Stop()
        {
            Console.WriteLine($"{Brand} {Model} is stoping...");
        }

        
    }
}
