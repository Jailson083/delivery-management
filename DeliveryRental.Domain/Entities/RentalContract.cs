using DeliveryRental.Domain.Enums;

namespace DeliveryRental.Domain.Entities
{
    public class RentalContract
    {
        public Guid Id { get; private set; }
        public Guid DeliveryDriverId { get; private set; }
        public Guid MotorcycleId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime ExpectedEndDate { get; private set; }
        public DateTime? EndDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public RentalPlan Plan { get; private set; }
        public decimal TotalCost { get; private set; }

        public RentalContract(Guid id, Guid deliveryDriverId, Guid motorcycleId, DateTime startDate, RentalPlan plan)
        {
            Id = id;
            DeliveryDriverId = deliveryDriverId;
            MotorcycleId = motorcycleId;
            StartDate = startDate;
            Plan = plan;
            ExpectedEndDate = startDate.AddDays((int)plan);
            TotalCost = CalculatePlanCost(plan);
        }

        public void SetExpectedEndDate(DateTime expectedEndDate)
        {
            if (expectedEndDate <= StartDate)
                throw new InvalidOperationException("ExpectedEndDate must be after StartDate.");

            ExpectedEndDate = expectedEndDate;
        }

        public void FinalizeRental(DateTime returnDate)
        {
            if (returnDate < StartDate)
                throw new InvalidOperationException("ReturnDate cannot be before StartDate.");

            ReturnDate = returnDate;

            var dailyRate = GetDailyRate(Plan);
            var contractedDays = (ExpectedEndDate.Date - StartDate.Date).Days;
            var actualDays = (ReturnDate.Value.Date - StartDate.Date).Days;

            if (ReturnDate > ExpectedEndDate)
            {
                var extraDays = (ReturnDate.Value.Date - ExpectedEndDate.Date).Days;
                TotalCost = contractedDays * dailyRate + (extraDays * 50m);
            }
            else if (ReturnDate < ExpectedEndDate)
            {
                var usedDays = (ReturnDate.Value.Date - StartDate.Date).Days;
                var unusedDays = contractedDays - usedDays;

                var costUsed = usedDays * dailyRate;
                var fine = CalculateUnusedPenalty(unusedDays, Plan, dailyRate);

                TotalCost = costUsed + fine;
            }
            else
            {
                TotalCost = contractedDays * dailyRate;
            }

            EndDate = DateTime.UtcNow;
        }
        private decimal CalculatePlanCost(RentalPlan plan) =>
            plan switch
            {
                RentalPlan.SevenDays => 30m * 7,
                RentalPlan.FifteenDays => 28m * 15,
                RentalPlan.ThirtyDays => 22m * 30,
                RentalPlan.FortyFiveDays => 20m * 45,
                RentalPlan.FiftyDays => 18m * 50,
                _ => throw new ArgumentOutOfRangeException(nameof(plan))
            };

        private decimal GetDailyRate(RentalPlan plan) =>
            plan switch
            {
                RentalPlan.SevenDays => 30m,
                RentalPlan.FifteenDays => 28m,
                RentalPlan.ThirtyDays => 22m,
                RentalPlan.FortyFiveDays => 20m,
                RentalPlan.FiftyDays => 18m,
                _ => throw new ArgumentOutOfRangeException(nameof(plan))
            };

        private decimal CalculateUnusedPenalty(int unusedDays, RentalPlan plan, decimal dailyRate)
        {
            decimal multiplier = plan switch
            {
                RentalPlan.SevenDays => 0.20m,
                RentalPlan.FifteenDays => 0.40m,
                _ => 0m
            };

            return unusedDays * dailyRate * multiplier;
        }
    }
}
