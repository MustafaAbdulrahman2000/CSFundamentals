namespace Lecture_025;

public class User
{
    [Required]
    [MaxLength(100)]
    public string? FirstName { get; set; }
    [Required]
    [MaxLength(4)]
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public int Age { get; set; }
}
