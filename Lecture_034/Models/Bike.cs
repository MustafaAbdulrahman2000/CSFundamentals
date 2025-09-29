
namespace Lecture_034;

public class Bike : Vehicle, IRentable
{
    public bool HasHelmetIncluded { get; set; }
    public decimal CalculateRentalCost(int days, bool? insuranceIncluded)
    {
        var baseCost = days * PricePerDay;

        var rentalCost = (insuranceIncluded == true) ? baseCost + (0.05m * days): baseCost;

        return rentalCost;
    }

    public override string GetDetails()
    {
        var result = HasHelmetIncluded ? "" : "n't";
        
        return $"Bike has{result} helmet included.";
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
