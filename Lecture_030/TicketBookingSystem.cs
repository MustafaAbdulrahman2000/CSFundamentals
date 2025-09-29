namespace Lecture_030;

public class TicketBookingSystem: IBookingService
{
    private readonly object _lockObject = new ();

    public int AvailableTickets { get; set; }

    public void BookTicket(User user)
    {
        lock(_lockObject)
        {
            if (user.TicketsRequested <= AvailableTickets)
            {
                AvailableTickets -= user.TicketsRequested;
                
                System.Console.WriteLine($"User [{user.UserId}] books [{user.TicketsRequested}] tickets.");

                ThreadPool.QueueUserWorkItem(LogBooking, user);
            }
        }
    }

    public void SequentialBooking(IEnumerable<User> users)
    {
        foreach (var user in users)
        {
            BookTicket(user);
        }
    }

    public void ThreadedBooking(IEnumerable<User> users)
    {
        // 1) Create an empty thread list.
        var threads = new List<Thread>();

        // 2) Loop and thread starting
        foreach (var user in users)
        {
            // 2.1) Create a thread for each booking operation.
            var thread = new Thread(() => BookTicket(user));

            // 2.2) Add thread to thread list.
            threads.Add(thread);

            // 2.3) Start thread.
            thread.Start();
        } 

        // 3) Join all threads.
        foreach (var thread in threads)
        {
            thread.Join();
        }

        // 4) Display operation summary.
        System.Console.WriteLine("Booking operations successfully executed with multithreaded version.");
    
    }

    private void LogBooking(object? state)
    {
        var user = state as User;

        File.AppendAllText("/BookingLogs.txt", $"User {user!.UserId} successfully booked {user.TicketsRequested} tickets.\n");
    }
}
