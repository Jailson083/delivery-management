namespace Application.DTOs.Messages
{
    public class MotorcycleCreatedEvent
    {
        public Guid Id { get; set; }
        public string Identifier { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Plate { get; set; } = string.Empty;
    }
}
