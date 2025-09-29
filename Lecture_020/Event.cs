namespace Lecture_020;

public class Event
{
    public string? EventName { get; set; }
    public DateTime Date { get; set; }
    public string? Location { get; set; }
    public IEnumerable<Attendee>? Attendees { get; set; }


    public event NotificationHandler<Attendee>? OnAttendeeNotification;
    public event NotificationHandler<Event>? OnEventNotification;

    public void StartEvent()
    {
        System.Console.WriteLine("The event is starting ..");
        OnEventNotification?.Invoke(this);
    }

    public void SpeakerChanged()
    {
        System.Console.WriteLine("The speaker was changed ..");
        OnEventNotification?.Invoke(this);
    }
}
