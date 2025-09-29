namespace Lecture_034;

public class Car : Vehicle, IRentable
{    
    public int NumberOfSeats { get; set; }
    public decimal CalculateRentalCost(int days, bool? insuranceIncluded)
    {
        var baseCost = days * PricePerDay;

        var rentalCost = (insuranceIncluded == true) ? baseCost + (0.15m * days): baseCost;

        return rentalCost;
    }

    public override string GetDetails()
    {
        return $"Car's number of seats is {NumberOfSeats}";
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
