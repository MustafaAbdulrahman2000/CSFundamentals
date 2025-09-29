using Lecture_034;

Vehicle[] vehicles =
{
    new Car
    {
        Id = 1,
        Model = "Toyota Corolla",
        NumberOfSeats = 5,
        PricePerDay = 50m,
        IsAvailable = true
    },

    new Bike
    {
        Id = 2,
        Model = "Honda CB500",
        HasHelmetIncluded = true,
        PricePerDay = 20,
        IsAvailable = true
    },

    new Truck
    {
        Id = 3,
        Model = "Volvo FH16",
        IsAvailable = true,
        LoadCapacity = 15,
        PricePerDay = 120
    }
};


foreach (var  vehicle in vehicles)
{
    System.Console.WriteLine(vehicle.GetDetails());
}