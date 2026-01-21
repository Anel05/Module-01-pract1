using System;

namespace Practice1
{
    class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public Vehicle(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public void StartEngine()
        {
            Console.WriteLine("Двигатель запущен.");
        }

        public void StopEngine()
        {
            Console.WriteLine("Двигатель остановлен.");
        }
    }
}
