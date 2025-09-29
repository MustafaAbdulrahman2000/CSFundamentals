namespace Lecture_034;

public abstract class Vehicle
{
    public int Id { get; set; }
    public string? Model { get; set; }
    public string? Brand { get; set; }
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; }
    public string? Notes { get; set; }

    public abstract string GetDetails();
}
