using Project.Models;

namespace Project.Containers
{
    public class Fleet
    {
        private List<Garage> garages = new();

        public void AddGarage(Garage garage)
        {
            garages.Add(garage);
            Console.WriteLine($"добавлен гараж {garage.Name} в автопарк.");
        }

        public void RemoveGarage(Garage garage)
        {
            if (garages.Remove(garage))
                Console.WriteLine($"удалён гараж {garage.Name} из автопарка.");
        }

        public IEnumerable<Garage> GetGarages()
        {
            return garages;
        }

        public IEnumerable<Vehicle> FindVehiclesByBrand(string brand)
        {
            return garages.SelectMany(g => g.GetVehicles())
                          .Where(v => v.Brand == brand);
        }
    }
}
