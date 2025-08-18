namespace DeliveryRental.Domain.Entities
{
    public class MotorcycleNotification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid MotorcycleId { get; set; }
        public string Identifier { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Plate { get; set; } = string.Empty;
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    }
}

