namespace Lecture_031;

public interface IStudentProcessingService
{
    public Task CalculateAsync(Student student, CancellationToken token, IProgress<string> progress);
}
