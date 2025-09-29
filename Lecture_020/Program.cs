
using Lecture_020;


var attendees = new List<Attendee>
{
    new Attendee { Name = "John Doe", Email = "john.doe@email.com" },
    new Attendee { Name = "Jane Smith", Email = "jane.smith@email.com" }
};

var workshop = new Event
{
    EventName = "Advanced C# Workshop",
    Date = DateTime.Now.AddDays(1),
    Location = "Conference Hall A",
    Attendees = attendees
};

var eventManager = new EventManager();



workshop.OnEventNotification += eventManager.SendEventNotification;
workshop.StartEvent();
workshop.SpeakerChanged();