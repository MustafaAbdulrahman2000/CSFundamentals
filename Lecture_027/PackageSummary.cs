namespace Lecture_027;

public class PackageSummary
{
    public int TotalProcessed { get; set; }
    public double AverageOutgoingWeight { get; set; }
    public int FragileIncomingCount { get; set; }
    public int FragileOutgoingCount { get; set; }

    public override string ToString()
    {
        return $"Total packages processed : {TotalProcessed} packages.\n" +
               $"Average of outgoing packages weight : {AverageOutgoingWeight} packages.\n" +
               $"Fragile incoming packages count : {FragileIncomingCount} packages.\n" +
               $"Fragile outgoing packages count : {FragileOutgoingCount} packages.\n";
    }
}
