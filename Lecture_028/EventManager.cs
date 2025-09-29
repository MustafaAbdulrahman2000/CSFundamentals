using System.Collections.Generic;
using System.Linq;

namespace Lecture_028;

public class EventManager
{
    public Dictionary<string, Event> Events { get; set; } = new();

    public void AddEvent(string eventName)
    {
        if (!string.IsNullOrEmpty(eventName) == true)
        {
            Events.Add(eventName, new Event());
        }
    }

    public bool InviteGuest(string eventName, string guestName)
    {
        if (Events.ContainsKey(eventName) == true)
        {
            if (!string.IsNullOrEmpty(guestName) == true)
            {
                Events[eventName].InvitedGuests.Add(guestName);
                return true;
            }

            return false;
        }

        return false;
    }

    public bool ConfirmAttendance(string eventName, string guestName)
    {
        if(Events.ContainsKey(eventName) == true && Events[eventName].InvitedGuests.SingleOrDefault(g => g == guestName) is not null)
        {
            Events[eventName].ConfirmedGuests.Add(guestName);
            Events[eventName].SortedConfirmedGuests.Add(guestName);
          
            if (Events[eventName].ConfirmationOrder.Last is null)
                Events[eventName].ConfirmationOrder.AddFirst(guestName);
            else
               Events[eventName].ConfirmationOrder.AddAfter(Events[eventName].ConfirmationOrder.Last!, guestName);

            return true;
        }

        return false;
    }

    public List<string> GetConfirmedGuestsSorted(string eventName)
    {
        if (Events.ContainsKey(eventName) == true)
        {
            return Events[eventName].SortedConfirmedGuests.ToList();
        }

        return [];
    }

    public List<string> GetConfirmationOrder(string eventName)
    {
        if (Events.ContainsKey(eventName) == true)
        {
            return Events[eventName].ConfirmationOrder.ToList();
        }

        return [];
    }

    public List<string> GetUnconfirmedGuests(string eventName)
    {
        if (Events.ContainsKey(eventName) == true)
        {
            return Events[eventName].InvitedGuests.Except(Events[eventName].ConfirmedGuests).ToList();
        }

        return [];
    }

    public List<string> FindCommonGuests(string eventName1, string eventName2)
    {
        if (Events.ContainsKey(eventName1) == true && Events.ContainsKey(eventName2) == true)
        {
            return Events[eventName1].ConfirmedGuests.Intersect(Events[eventName2].ConfirmedGuests).ToList();
        }

        return [];
    }
}
