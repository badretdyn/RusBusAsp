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
    [Route("api/buses")]
    public class BusController : ControllerBase
    {
        private readonly RusBusContext _db;
        private readonly JwtService _jwtService;

        public BusController(RusBusContext db, JwtService jwtService) { _db = db; _jwtService = jwtService; }

        [HttpGet]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetBuses()
        {
            //if (!User.IsInRole("Admin"))
            //{
            //    return Forbid(); // 403
            //}

            try
            {
                var buses = await BusRepos.Get(_db);
                return Ok(buses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpGet("{id}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetBusById(string id)
        {
            try
            {
                var bus = await BusRepos.GetById(id, _db);
                return Ok(bus);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPut("edit")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> EditBusById([FromBody] Bus bus)
        {
            try
            {
                await BusRepos.EditById(bus.Id, bus.Number, bus.Seats, _db);
                return Ok($"bus {bus.Number} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddBus([FromBody] Bus bus)
        {
            try
            {
                await BusRepos.Add(bus.Number, bus.Seats, _db);
                return Ok($"bus {bus.Number} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteBus(string id)
        {
            try
            {
                await BusRepos.Delete(id, _db);
                return Ok($"bus {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }
    }
}
