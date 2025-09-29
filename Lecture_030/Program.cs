using Lecture_030;

// 1) Create users list.
var users = new List<User>
{
    new () { UserId = 1, TicketsRequested = 10},
    new () { UserId = 2, TicketsRequested = 25},
    new () { UserId = 3, TicketsRequested = 50},
    new () { UserId = 4, TicketsRequested = 20},
    new () { UserId = 5, TicketsRequested = 30},
};

// 2) Create booking system instance.
var bookingSystem = new TicketBookingSystem();

// 3) Set initial available tickets value.  
bookingSystem.AvailableTickets = 100;

// 4) Execute booking operations sequentially.
bookingSystem.SequentialBooking(users);

// 5) Execute booking operations using multithreading.
bookingSystem.ThreadedBooking(users);
