using Lecture_028;

var eventManager = new EventManager();

eventManager.AddEvent("TechSummit2025");
eventManager.AddEvent("DesignExpo2025");

var invitation1 =  eventManager.InviteGuest("TechSummit2025", "Alice");
var invitation2 = eventManager.InviteGuest("TechSummit2025", "Bob");
var invitation3 = eventManager.InviteGuest("TechSummit2025", "Charlie");
var invitation4 = eventManager.InviteGuest("DesignExpo2025", "Bob");
var invitation5 = eventManager.InviteGuest("DesignExpo2025", "Dana");

var confirmation1 = eventManager.ConfirmAttendance("TechSummit2025", "Alice");
var confirmation2 = eventManager.ConfirmAttendance("TechSummit2025", "Charlie");
var confirmation3 = eventManager.ConfirmAttendance("TechSummit2025", "Bob");
var confirmation4 = eventManager.ConfirmAttendance("DesignExpo2025", "Bob");
var confirmation5 = eventManager.ConfirmAttendance("DesignExpo2025", "Dana");


var sortedGuests = eventManager.GetConfirmedGuestsSorted("TechSummit2025"); // → [Alice, Bob, Charlie]

foreach (var guest in sortedGuests)
{
    System.Console.WriteLine(guest);
}
System.Console.WriteLine("========================");

var confirmationOrder = eventManager.GetConfirmationOrder("TechSummit2025"); // → [Alice, Charlie, Bob]

foreach (var confirmation in confirmationOrder)
{
    System.Console.WriteLine(confirmation);
}
System.Console.WriteLine("========================");

var unconfirmedGuests = eventManager.GetUnconfirmedGuests("TechSummit2025"); // → []

foreach (var guest in unconfirmedGuests)
{
    System.Console.WriteLine(guest);
}
System.Console.WriteLine("========================");

var commonGuests = eventManager.FindCommonGuests("TechSummit2025", "DesignExpo2025"); // → { Bob }

foreach (var guest in commonGuests)
{
    System.Console.WriteLine(guest);
}
System.Console.WriteLine("========================");