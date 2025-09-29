namespace Lecture_025;

public class Product
{
    [Required]
    [MaxLength(5)]
    public string? Name { get; set; }
    public decimal Price { get; set; }
    [Required]
    public string? Description { get; set; }
    [MaxLength(11)]
    public string? Category { get; set; }
}
