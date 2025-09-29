namespace Lecture_033;

public interface IAcademicService
{
    IEnumerable<Student> GetStudentsByMajor(string major);
    
    IEnumerable<Performance> GetPerformanceByStudent(string studentId);
    
    IEnumerable<string> GetCourseTitles(IEnumerable<Course> courses);

    Student UpdateStudentMajor(Student student, string newMajor);
    
    string GenerateAcademicSummary(string studentId);
}
