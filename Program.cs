
using System;

namespace Practice1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Toyota", "Camry", 2024, 5, "Автомат");
            Motorcycle moto = new Motorcycle("Lexus", "TR700", 2020, "Спорт", true);

            Garage garage1 = new Garage();
            garage1.AddVehicle(car);
            garage1.AddVehicle(moto);

            Fleet fleet = new Fleet();
            fleet.AddGarage(garage1);

            Vehicle found = fleet.FindVehicle("KIA");
            Vehicle found1 = fleet.FindVehicle("Toyota");

            if (found != null)
            {
                Console.WriteLine($"Найдено транспортное средство: {found.Brand} {found.Model}");
                found.StartEngine();
               
            }

            if (found1 != null)
            {
                Console.WriteLine($"Найдено транспортное средство: {found1.Brand} {found1.Model}");
                found1.StartEngine();
                found1.StopEngine();
            }



            garage1.RemoveVehicle(moto);
            Console.WriteLine("Мотоцикл удалён из гаража");

            Console.ReadKey();
        }
    }
}
