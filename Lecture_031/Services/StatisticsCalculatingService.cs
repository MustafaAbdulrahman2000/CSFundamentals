namespace Lecture_031;

public class StatisticsCalculatingService
{
    public BatchStatistics CalculateStatistics(IEnumerable<Student> students)
    {
        if (students.Any())
        {
            var processedStudents = students.Where(s => s.GPA != 0d).ToList();

            var batchStatistics = new BatchStatistics
            {
                HighestGPA = processedStudents.Max(s => s.GPA),
                AverageGPA = processedStudents.Average(s => s.GPA),
                PassedCount = processedStudents.Where(s => s.Passed == true).Count(),
                FailedCount = processedStudents.Where(s => s.Passed == false).Count(),
                TopStudentName = processedStudents.OrderByDescending(s => s.GPA).ElementAt(0).Name
            };

            return batchStatistics;
        }

        return new ();
    }
}
