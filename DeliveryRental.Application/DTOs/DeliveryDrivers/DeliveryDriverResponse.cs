namespace DeliveryRental.Application.DTOs.DeliveryDrivers
{
    public class DeliveryDriverResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Cnpj { get; set; }
        public DateTime BirthDate { get; set; }
        public string CnhNumber { get; set; }
        public string CnhType { get; set; }
        public string CnhImagePath { get; set; }
    }
}

