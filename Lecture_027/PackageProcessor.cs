namespace Lecture_027;

public class PackageProcessor
{
    private Stack<Package> _incomingPackages;
    private Queue<Package> _outgoingPackage;

    public PackageProcessor()
    {
        _incomingPackages = new Stack<Package>();
        _outgoingPackage = new Queue<Package>();
    }


    public int LoadIncomingPackages(List<Package> packages)
    {
        // Load all packages to incoming package stack.
        foreach (var package in packages)
            _incomingPackages.Push(package);

        // Get count of fragile packages incoming today.
        return _incomingPackages.Count(p => p.IsFragile == true && p.ReceivedDate.Date == DateTime.Today);
    }

    public List<Package> PrepareOutgoingPackages(int count)
    {
        // Transfer packages to outgoing packages.
        for (int i = 1; i <= count; ++i)
        {
            var transferredPackage = _incomingPackages.Pop();
            _outgoingPackage.Enqueue(transferredPackage);
        }

        // Get the list of heaviest packages in outgoing packages.
        return _outgoingPackage.OrderByDescending(p => p.Weight).Take(3).ToList();
    }

    public PackageSummary GetSummary()
    {
        // Prepare package summary statistics.
        var totalProcessed = _incomingPackages.Count + _outgoingPackage.Count;
        var averageOutgoingWeight = _outgoingPackage.Average(p => p.Weight);
        var fragileIncomingPackages = _incomingPackages.Count(p => p.IsFragile == true);
        var fragileOutgoingPackages = _outgoingPackage.Count(p => p.IsFragile == true);

        // Get package summary data.
        return new PackageSummary
        {
            TotalProcessed = totalProcessed,
            AverageOutgoingWeight = averageOutgoingWeight,
            FragileIncomingCount = fragileIncomingPackages,
            FragileOutgoingCount = fragileOutgoingPackages
        };
    }

    public Package? SearchPackage(string package)
    {
        var matchedPackage = _incomingPackages.FirstOrDefault(p => p.PackageId == package) is null ? _outgoingPackage.FirstOrDefault(p => p.PackageId == package): _incomingPackages.FirstOrDefault(p => p.PackageId == package);

        return matchedPackage;
    }
}
