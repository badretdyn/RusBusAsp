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
    [Route("api/cities")]
    public class CityController : ControllerBase
    {
        private readonly RusBusContext _db;
        private readonly JwtService _jwtService;

        public CityController(RusBusContext db, JwtService jwtService) { _db = db; _jwtService = jwtService; }

        [HttpGet]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetCities()
        {
            try
            {
                var cities = await CityRepos.Get(_db);
                return Ok(cities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpGet("{id}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetCityById(string id)
        {
            try
            {
                var city = await CityRepos.GetById(id, _db);
                return Ok(city);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPut("edit")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> EditCityById([FromBody] City city)
        {
            try
            {
                await CityRepos.EditById(city.Id, city.Name, _db);
                return Ok($"city {city.Name} added");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddCity([FromBody] City city)
        {
            try
            {
                await CityRepos.Add(city.Name, _db);
                return Ok($"city {city.Name} added");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteCity(string id)
        {
            try
            {
                await CityRepos.Delete(id, _db);
                return Ok($"city {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }
    }
}
