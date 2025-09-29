using Lecture_027;

var packageProcessor = new PackageProcessor();

var incomingPackages = new List<Package>
{
    new()
    {
        PackageId = "PKG001",
        Sender = "Alice",
        Recipient = "Bob",
        ReceivedDate = new DateTime(2025,05,27),
        Weight = 2.5,
        IsFragile = false
    },
    new()
    {
        PackageId = "PKG002",
        Sender = "Charles",
        Recipient = "Diana",
        ReceivedDate = new DateTime(2025,05,27),
        Weight = 5.0,
        IsFragile = true
    },
    new()
    {
        PackageId = "PKG003",
        Sender = "Eve",
        Recipient = "Frank",
        ReceivedDate = new DateTime(2025,05,27),
        Weight = 1.2,
        IsFragile = false
    },
    new()
    {
        PackageId = "PKG004",
        Sender = "Grace",
        Recipient = "Heidi",
        ReceivedDate = new DateTime(2025,05,27),
        Weight = 3.3,
        IsFragile = false
    },
    new()
    {
        PackageId = "PKG005",
        Sender = "Ivan",
        Recipient = "Judy",
        ReceivedDate = new DateTime(2025,05,27),
        Weight = 4.5,
        IsFragile = true
    }
};

// Load incoming packages.
var fragilePackagesToday = packageProcessor.LoadIncomingPackages(incomingPackages);

System.Console.WriteLine($"Fragile Packages incoming today: [{fragilePackagesToday}] packages.");

// Prepare 3 outgoing packages.
System.Console.WriteLine($"Heaviest 3 outgoing packages:");

foreach (var package in packageProcessor.PrepareOutgoingPackages(3))
{
    System.Console.WriteLine($"[{package.PackageId}] ({package.Weight} ton)");
}

// Get package summary.
System.Console.WriteLine($"package summary:");
System.Console.WriteLine(packageProcessor.GetSummary());

// Search PKG002. 
var matchedPackage = packageProcessor.SearchPackage("PKG002");
System.Console.WriteLine(matchedPackage is not null ? "PKG002 is found": "PKG002 isn't found");
