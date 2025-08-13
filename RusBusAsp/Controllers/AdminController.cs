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
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly RusBusContext _db;
        private readonly JwtService _jwtService;

        public AdminController(RusBusContext db, JwtService jwtService) { _db = db; _jwtService = jwtService; }

        [HttpGet("adminstatus")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult CheckAdminStatus()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole == "Admin") return Ok();
            return Forbid();
        }
    }
}
