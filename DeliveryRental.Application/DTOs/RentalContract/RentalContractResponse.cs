namespace DeliveryRental.Application.DTOs.Rentals
{
    public class RentalContractResponse
    {
        public Guid Id { get; set; }
        public Guid DeliveryDriverId { get; set; }
        public Guid MotorcycleId { get; set; }
        public int RentalPlanDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpectedEndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public decimal TotalCost { get; set; }

        public RentalPlan Plan { get; set; }

        public DateTime? EndDate { get; set; }

    }
}

