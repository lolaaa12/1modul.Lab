namespace Project.Models
{
    public class Motorcycle : Vehicle
    {
        public string BodyType { get; }
        public bool HasBox { get; }

        public Motorcycle(string brand, string model, int year, string bodyType, bool hasBox)
            : base(brand, model, year)
        {
            BodyType = bodyType;
            HasBox = hasBox;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"Мотоцикл {Brand} {Model} ({BodyType}, бокс: {HasBox}) завёлся.");
        }
    }
}
