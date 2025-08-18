namespace DeliveryRental.Domain.Entities
{
    public class Motorcycle
    {
        public Guid Id { get; private set; }
        public int Year { get; private set; }
        public string Identifier { get; private set; }
        public string Model { get; private set; } = string.Empty;
        public string Plate { get; private set; } = string.Empty;

        public Motorcycle(Guid id, string identifier, int year, string model, string plate)
        {
            Id = id;
            Identifier = identifier;
            Year = year;
            Model = model;
            Plate = plate;
        }

        public void UpdatePlate(string newPlate)
        {
            Plate = newPlate;
        }

        public void UpdateIdentifier(string newIdentifier)
        {
            Identifier = newIdentifier;
        }
    }
}
