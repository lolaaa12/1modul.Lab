
using Project.Models;
using Project.Containers;

class Program
{
    static void Main()
    {
        
        var car1 = new Car("Toyota", "Camry", 2020, 4, "Automatic");
        var car2 = new Car("BMW", "X5", 2022, 5, "Manual");
        var moto1 = new Motorcycle("Yamaha", "R1", 2019, "Sport", false);

        
        var garage1 = new Garage("гараж 1");
        var garage2 = new Garage("гараж 2");

        
        garage1.AddVehicle(car1);
        garage1.AddVehicle(moto1);
        garage2.AddVehicle(car2);

       
        var fleet = new Fleet();
        fleet.AddGarage(garage1);
        fleet.AddGarage(garage2);

       
        Console.WriteLine("\nПоиск транспорта по бренду 'Toyota':");
        foreach (var v in fleet.FindVehiclesByBrand("Toyota"))
        {
            Console.WriteLine(v);
        }
    }
}
