namespace Lecture_032;

public class Enrollment
{
    public int EnrollmentId { get; set; }
    public Student? Student { get; set; }
    public Course? Course { get; set; }
    public string? Status { get; set; }
    public DateTime EnrolledOn { get; set; }
}
