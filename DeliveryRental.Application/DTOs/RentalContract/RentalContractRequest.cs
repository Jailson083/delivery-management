namespace DeliveryRental.Application.DTOs.Rentals
{
    public class RentalContractRequest
    {
        public Guid DeliveryDriverId { get; set; }
        public Guid MotorcycleId { get; set; }
        public DateTime StartDate { get; set; }
        public RentalPlan Plan { get; set; }
    }
}

