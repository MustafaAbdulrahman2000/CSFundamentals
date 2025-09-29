
namespace Lecture_031;

public class BatchProcessingService : IBatchProcessingService
{
    private readonly IStudentProcessingService _studentService;
    public BatchProcessingService(IStudentProcessingService studentService)
    {
        _studentService = studentService;
    }

    public async Task StartProcessingAsync(IEnumerable<Student> students, CancellationToken token, IProgress<double> progress)
    {
        if (!students.Any())
            return;

        int completedCount = 0;
        int totalStudents = students.Count();

        var tasks = students.Select(async student =>
        {
            var studentProgress = new Progress<string>(m => System.Console.WriteLine(m));
            await _studentService.CalculateAsync(student, token, studentProgress);

            Interlocked.Increment(ref completedCount);
            progress.Report((double)(completedCount / totalStudents) * 100);

        });

        await Task.WhenAll(tasks);

        if (!token.IsCancellationRequested)
        {
            progress.Report(100);
            System.Console.WriteLine("All students processed.");
        }
        else
        {
            System.Console.WriteLine("Batch processing cancelled.");
        }
    }
}
