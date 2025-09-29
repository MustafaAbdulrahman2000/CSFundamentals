namespace Lecture_032;

[Serializable]
public class PlatformData
{
    public List<Student>? Students { get; set; }
    public List<Course>? Courses { get; set; }
    public List<Enrollment>? Enrollments { get; set; }
}
