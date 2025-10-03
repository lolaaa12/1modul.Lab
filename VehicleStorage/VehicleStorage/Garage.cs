using Project.Models;

namespace Project.Containers
{
    public class Garage
    {
        public string Name { get; }
        private List<Vehicle> vehicles = new();

        public Garage(string name)
        {
            Name = name;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
            Console.WriteLine($"В гараж {Name} добавлен {vehicle}.");
        }

        public void RemoveVehicle(Vehicle vehicle)
        {
            if (vehicles.Remove(vehicle))
                Console.WriteLine($"Из гаража {Name} удалён {vehicle}.");
        }

        public IEnumerable<Vehicle> GetVehicles()
        {
            return vehicles;
        }
    }
}
