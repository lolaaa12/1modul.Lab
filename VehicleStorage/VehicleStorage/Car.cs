namespace Project.Models
{
    public class Car : Vehicle
    {
        public int Doors { get; }
        public string Transmission { get; }

        public Car(string brand, string model, int year, int doors, string transmission)
            : base(brand, model, year)
        {
            Doors = doors;
            Transmission = transmission;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"Автомобиль {Brand} {Model} ({Doors} дверей, {Transmission}) завёлся.");
        }
    }
}
