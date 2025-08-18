public enum RentalPlan
{
    SevenDays = 7,
    FifteenDays = 15,
    ThirtyDays = 30,
    FortyFiveDays = 45,
    FiftyDays = 50
}

public static class RentalPlanExtensions
{
    public static decimal GetDailyRate(this RentalPlan plan)
    {
        return plan switch
        {
            RentalPlan.SevenDays => 30.00m,
            RentalPlan.FifteenDays => 28.00m,
            RentalPlan.ThirtyDays => 22.00m,
            RentalPlan.FortyFiveDays => 20.00m,
            RentalPlan.FiftyDays => 18.00m,
            _ => throw new ArgumentOutOfRangeException(nameof(plan))
        };
    }

    public static decimal GetEarlyReturnPenaltyPercentage(this RentalPlan plan)
    {
        return plan switch
        {
            RentalPlan.SevenDays => 0.20m,
            RentalPlan.FifteenDays => 0.40m,
            _ => 0.0m
        };
    }
}

