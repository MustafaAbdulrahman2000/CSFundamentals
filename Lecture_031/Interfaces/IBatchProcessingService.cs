namespace Lecture_031;

public interface IBatchProcessingService
{
    public Task StartProcessingAsync(IEnumerable<Student> students, CancellationToken token, IProgress<double> progress);
}
