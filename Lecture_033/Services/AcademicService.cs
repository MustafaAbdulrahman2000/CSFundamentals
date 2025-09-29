
namespace Lecture_033;

public class AcademicService : IAcademicService
{

    public List<Student>? Students { get; set; }
    public List<Course>? Courses { get; set; }
    public List<StudentPerformance>? StudentPerformances { get; set; }

    public AcademicService(List<Student>? students, List<Course>? courses, List<StudentPerformance>? studentPerformances)
    {
        Students = students;
        Courses = courses;
        StudentPerformances = studentPerformances;
    }

    public string GenerateAcademicSummary(string studentId)
    {
        var student = StudentPerformances!.Find(sp => sp.StudentId == studentId);
        var academicSummary = "";

        foreach (var performance in student!.PerformanceList!)
        {
            academicSummary += performance.ToString() + "\n";
        }

        return academicSummary;
    }

    public IEnumerable<string> GetCourseTitles(IEnumerable<Course> courses)
    {
        foreach (var course in courses)
        {
            yield return course.Title!;
        }

    }

    public IEnumerable<Performance> GetPerformanceByStudent(string studentId)
    {
        var student = StudentPerformances!.Find(sp => sp.StudentId == studentId);

        foreach (var performance in student!.PerformanceList!)
        {
            yield return performance;
        }
    }

    public IEnumerable<Student> GetStudentsByMajor(string major)
    {
        foreach (var student in Students!)
        {
            if (student.Major == major)
                yield return student;
        }
    }

    public Student UpdateStudentMajor(Student student, string newMajor)
    {
        var newStudent = student with { Major = newMajor };

        return newStudent;
    }
}
