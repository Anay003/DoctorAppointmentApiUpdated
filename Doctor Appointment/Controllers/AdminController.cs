using Doctor_Appointment.Context;
using Doctor_Appointment.DTO;
using Doctor_Appointment.JwtHelpers;
using Doctor_Appointment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Appointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtTokenGenerator _token;

        public AdminController(AppDbContext db, JwtTokenGenerator token)
        {
            _db = db;
            _token = token;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var admin = await _db.UserAccounts.FirstOrDefaultAsync(u => u.Email == dto.Email && u.Role == "Admin");

            if (admin == null || !BCrypt.Net.BCrypt.Verify(dto.Password, admin.PasswordHash))
            {
                return Unauthorized("Invalid admin credentials");
            }

            var token = _token.GenerateToken(admin.Id, admin.Email, "Admin");

            return Ok(new{Message = "Admin login successful",
                Token = token,
                AdminId = admin.Id
            });
        }
    }
}
