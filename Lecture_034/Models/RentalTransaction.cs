namespace Lecture_034;

public class RentalTransaction
{
    public int TransactionId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public string? CustomerName { get; set; }
    public int RentalDays { get; set; }
    public bool? InsuranceIncluded { get; set; }
    public DateTime RentalDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal TotalCost { get; set; }
}
