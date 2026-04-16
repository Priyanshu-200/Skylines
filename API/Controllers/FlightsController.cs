using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers
{
    public class FlightsController(AppDbContext context) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<Flight>>> GetFlights()
        {
            return await context.Flights.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Flight>> GetFlightDetails(string id)
        {
            var flight = await context.Flights.FindAsync(id);
            if (flight is null) return NotFound();
            return flight;
        }
    }
}
