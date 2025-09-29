using System.Collections.Generic;

namespace Lecture_028;

public class Event
{
    public string? EventName { get; set; }
    public HashSet<string> InvitedGuests { get; set; } = new();
    public HashSet<string> ConfirmedGuests { get; set; } = new();
    public SortedSet<string> SortedConfirmedGuests { get; set; } = new();
    public LinkedList<string> ConfirmationOrder { get; set; } = new();
}
