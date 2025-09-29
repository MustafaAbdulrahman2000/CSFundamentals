namespace Lecture_031;

public class Student
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public List<SubjectMark>? Subjects { get; set; }
    public double FinalScore { get; set; }
    public double GPA { get; set; }
    public bool Passed { get; set; }
}
