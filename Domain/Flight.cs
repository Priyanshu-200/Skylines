using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Flight
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string FlightNumber { get; set; }
        public required string FromCity { get; set; }
        public required string ToCity { get; set; }
        public required DateTime DepartureTime { get; set; }
        public required DateTime ArrivalTime { get; set; }
        public required decimal Price { get; set; }
        public required int AvailableSeats { get; set; }
    }
}
