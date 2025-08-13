using Microsoft.AspNetCore.Mvc;
using RusBusDb.Reposes;
using RusBusDb;
using Microsoft.AspNetCore.Authorization;
using RusBusAsp.Services;
using RusBusDb.Entities;
using System.Security.Claims;

namespace RusBusAsp.Controllers
{
    [ApiController]
    [Route("api/trips")]
    public class TripsController : ControllerBase
    {
        private readonly RusBusContext _db;
        private readonly JwtService _jwtService;

        public TripsController(RusBusContext db, JwtService jwtService) { _db = db; _jwtService = jwtService; }

        [HttpGet]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetTrips()
        {
            try
            {
                var trips = await TripRepos.Get(_db);
                return Ok(trips);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpGet("{id}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetTripById(string id)
        {
            try
            {
                var trip = await TripRepos.GetById(id, _db);
                return Ok(trip);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPut("edit")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> EditTripById([FromBody] Trip trip)
        {
            try
            {
                await TripRepos.EditById(trip.Id, trip.BusId, trip.StartId, trip.EndId, trip.Date, _db);
                return Ok($"trip {trip.Id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddTrip([FromBody] Trip trip)
        {
            try
            {
                await TripRepos.Add(trip.BusId, trip.StartId, trip.EndId, trip.Date, _db);
                return Ok($"trip {trip.Id} added");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteTrip(string id)
        {
            try
            {
                await TripRepos.Delete(id, _db);
                return Ok($"trip {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }
    }
}
