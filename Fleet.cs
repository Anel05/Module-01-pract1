using System.Collections.Generic;

namespace Practice1
{
    class Fleet
    {
        public List<Garage> Garages { get; set; } = new List<Garage>();

        public void AddGarage(Garage garage)
        {
            Garages.Add(garage);
        }

        public void RemoveGarage(Garage garage)
        {
            Garages.Remove(garage);
        }

        public Vehicle FindVehicle(string brand)
        {
            foreach (var garage in Garages)
            {
                foreach (var vehicle in garage.Vehicles)
                {
                    if (vehicle.Brand == brand)
                        return vehicle;
                }
            }
            return null;
        }
    }
}
