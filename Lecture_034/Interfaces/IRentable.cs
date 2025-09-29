namespace Lecture_034;

public interface IRentable
{
    decimal CalculateRentalCost(int days, bool? insuranceIncluded);
    
    void Rent(int days, bool? insuranceIncluded, DateTime? returnDate);
}
