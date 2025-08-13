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
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly RusBusContext _db;
        private readonly JwtService _jwtService;

        public UserController(RusBusContext db, JwtService jwtService) { _db = db; _jwtService = jwtService; }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetUsers()
        {
            //if (!User.IsInRole("Admin"))
            //{
            //    return Forbid(); // 403
            //}

            try
            {
                var users = await UserRepos.Get(_db);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetUserById(string id)
        {
            try
            {
                var user = await UserRepos.GetById(id, _db);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPut("edit")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> EditUserById([FromBody] User user)
        {
            try
            {
                await UserRepos.EditById(user.Id, user.Login, user.Password, _db);
                return Ok($"user {user.Login} edited");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPut("editbyuser")]
        [Authorize]
        public async Task<IActionResult> EditByUser([FromBody] User user)
        {
            try
            {
                await UserRepos.EditById(user.Id, user.Login, user.Password, _db);
                return Ok($"user {user.Login} edited");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpPost("add")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            try
            {
                await UserRepos.Add(user.Login, user.Password, Role.User, _db);
                return Ok($"user {user.Login} added");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                await UserRepos.Delete(id, _db);
                return Ok($"user {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex.Message}");
            }
        }
    }
}
