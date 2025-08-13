using Microsoft.AspNetCore.Mvc;
using RusBusDb.Reposes;
using RusBusDb;
using RusBusDb.Entities;
using RusBusAsp.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.Extensions.Options;

namespace RusBusAsp.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly RusBusContext _db;
        private readonly JwtService _jwtService;

        public AuthController(RusBusContext db, JwtService jwtService) { _db = db; _jwtService = jwtService; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User userData)
        {
            try
            {
                if (userData != null)
                {
                    await UserRepos.Add(userData.Login, userData.Password, Role.User, _db);
                    return Ok(new { message = $"user {userData.Login} created" });
                }
                return StatusCode(400, "registration error");
            }
            catch (Exception ex)
            {
                return StatusCode(400, $"registration error {ex.Message}");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] User userData,
            [FromServices] IOptions<AdminCredentials> adminOptions)
        {
            try
            {
                // admin
                var admin = adminOptions.Value;
                if (userData.Login == admin.Login && userData.Password == admin.Password)
                {
                    var adminUser = new User(admin.Login, admin.Password, Role.Admin);
                    var token_ = _jwtService.GenerateToken(adminUser);
                    return Ok(new { token = token_ });
                }

                // user
                var user = await UserRepos.Find(userData.Login, userData.Password, Role.User, _db);
                if (user != null)
                {
                    var token_ = _jwtService.GenerateToken(user);
                    return Ok(new { token = token_ });
                }
                return Unauthorized("invalid username or password");
            }
            catch (Exception ex)
            {
                return StatusCode(400, $"athentication error {ex.Message}");
            }
        }

        [HttpGet("protected")]
        [Authorize]
        public IActionResult Protected()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userLogin = User.FindFirst(ClaimTypes.Name)?.Value;

            return Ok(new { message = $"this is a test protected endpoint {userId} {userLogin}" });
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            return Ok(new { message = "logout successful" });
        }

        [HttpGet("getprofileinfo")]
        [Authorize]
        public IActionResult GetProfileInfo()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userLogin = User.FindFirst(ClaimTypes.Name)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            //var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            //Console.WriteLine(authHeader);

            return Ok(new { id = userId, login = userLogin, role = userRole });
        }
    }
}
