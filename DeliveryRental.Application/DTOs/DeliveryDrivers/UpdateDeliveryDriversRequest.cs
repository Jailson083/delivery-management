namespace DeliveryRental.Application.DTOs.DeliveryDrivers
{
    public class UpdateDeliveryDriversRequest
    {
        public string Name { get; set; }
        public string CNPJ { get; set; }
        public DateTime BirthDate { get; set; }
        public string CNHNumber { get; set; }
        public string CNHType { get; set; } 
        public string CNHImagePath { get; set; }
    }
}

