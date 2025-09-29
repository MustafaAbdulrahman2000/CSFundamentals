namespace Lecture_025;

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string>? ErrorMessages { get; set; } = new List<string>();
}
