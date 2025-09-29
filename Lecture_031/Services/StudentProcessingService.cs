
namespace Lecture_031;

public class StudentProcessingService : IStudentProcessingService
{
    public async Task CalculateAsync(Student student, CancellationToken token, IProgress<string> progress)
    {
        // 1) Initialization & Progress starting. 
        progress.Report($"Started Processing: {student.Name}");

        if (token.IsCancellationRequested)
            return;

        // 2) Validate student data.
        if (student.Subjects!.Count == 0)
            return;

        // 3) Prepare for calculation.
        double totalWeightedScore = 0d;
        double totalWeight = 0d;
        int count = 1;

        // 4) Loop through each subject.
        foreach (var subject in student.Subjects)
        {
            if (token.IsCancellationRequested)
            {
                progress.Report($"{student.Name}: Progressing cancelled by user.");
                return;
            }

            await Task.Delay(50);

            totalWeightedScore += subject.Score * subject.Weight;
            totalWeight += subject.Weight;

            progress.Report($"{student.Name}: Processing subject {count++} of {student.Subjects.Count} - {subject.Subject}");
        }

        student.FinalScore = (totalWeightedScore / totalWeight);
        student.GPA = (student.FinalScore / 25);
        student.Passed = (student.GPA >= 2.0d);

        progress.Report($"{student.Name}: GPA = {student.GPA}, Status = {(student.Passed ? "Passed" : "Failed")}");

    }
}
