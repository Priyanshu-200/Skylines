using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public class DbInitializer
    {
        public static async Task SeedData(AppDbContext context)
        {
            if (context.Flights.Any()) return;
            var flights = new List<Flight>
            {
                new() 
                {
                    FlightNumber = "AI101",
                    FromCity = "Delhi",
                    ToCity = "Mumbai",
                    DepartureTime = DateTime.UtcNow.AddHours(2),
                    ArrivalTime = DateTime.UtcNow.AddHours(4),
                    Price = 5200.00m,
                    AvailableSeats = 120
                },
                new() 
                {
                    FlightNumber = "6E204",
                    FromCity = "Bangalore",
                    ToCity = "Hyderabad",
                    DepartureTime = DateTime.UtcNow.AddHours(1),
                    ArrivalTime = DateTime.UtcNow.AddHours(2.5),
                    Price = 3100.00m,
                    AvailableSeats = 90
                },
                new()
                {
                    FlightNumber = "UK789",
                    FromCity = "Pune",
                    ToCity = "Chennai",
                    DepartureTime = DateTime.UtcNow.AddDays(1).AddHours(3),
                    ArrivalTime = DateTime.UtcNow.AddDays(1).AddHours(5),
                    Price = 4500.00m,
                    AvailableSeats = 75
                },
                new()
                {
                    FlightNumber = "SG450",
                    FromCity = "Jaipur",
                    ToCity = "Delhi",
                    DepartureTime = DateTime.UtcNow.AddHours(5),
                    ArrivalTime = DateTime.UtcNow.AddHours(6),
                    Price = 2200.00m,
                    AvailableSeats = 60
                },
                new()
                {
                    FlightNumber = "AI560",
                    FromCity = "Kolkata",
                    ToCity = "Goa",
                    DepartureTime = DateTime.UtcNow.AddDays(2).AddHours(4),
                    ArrivalTime = DateTime.UtcNow.AddDays(2).AddHours(6.5),
                    Price = 6800.00m,
                    AvailableSeats = 110
                }
            };

            await context.Flights.AddRangeAsync(flights);
            await context.SaveChangesAsync();

        }
    }
}
