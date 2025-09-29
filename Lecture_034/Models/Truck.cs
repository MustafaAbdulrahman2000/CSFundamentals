
namespace Lecture_034;

public class Truck : Vehicle, IRentable
{
    public double LoadCapacity { get; set; }
    public decimal CalculateRentalCost(int days, bool? insuranceIncluded)
    {
        var baseCost = days * PricePerDay;

        var rentalCost = (insuranceIncluded == true) ? baseCost + (0.1m * days): baseCost;

        return rentalCost;
    }

    public override string GetDetails()
    {
        return $"Truck's load capacity is {LoadCapacity}";
    }

    public void Rent(int days, bool? insuranceIncluded, DateTime? returnDate)
    {
        if (IsAvailable)
        {
            IsAvailable = false;

            var rentalCost = CalculateRentalCost(days, insuranceIncluded);

            var rentalTransaction = new RentalTransaction
            {
                InsuranceIncluded = insuranceIncluded,
                RentalDate = DateTime.Now,
                ReturnDate = returnDate,
                RentalDays = (returnDate - DateTime.Now)!.Value.Days,
                TotalCost = rentalCost,
            };
        }

        return;
    }
}
