namespace Lecture_020;

public delegate void NotificationHandler<T>(T item); 

public class EventManager
{
    public void SendEmailNotification(Attendee attendee)
    {
        System.Console.WriteLine($"Sending email to {attendee.Name} at {attendee.Email}");
    }

    public void SendEventNotification(Event ev)
    {
        foreach (var attendee in ev.Attendees!)
        {
            SendEmailNotification(attendee);
        }
    }
}
