using BCrypt.Net;
using Doctor_Appointment.Context;
using Doctor_Appointment.DTO;
using Doctor_Appointment.JwtHelpers;
using Doctor_Appointment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Appointment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : Controller
    {
        private readonly AppDbContext _db;
        private readonly JwtTokenGenerator _token;
        public DoctorController(AppDbContext context, JwtTokenGenerator generateToken)
        {
            _db = context;
            _token = generateToken;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Doctor doctor)
        {
            try
            {
                _db.Doctors.Add(doctor);
                await _db.SaveChangesAsync();

                var account = new UserAccount
                {
                    Email = doctor.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(doctor.Password),
                    Role = "Doctor"
                };

                _db.UserAccounts.Add(account);
                await _db.SaveChangesAsync();

                return Ok(new { doctor, account });
            }
            catch (Exception ex)
            {
                return BadRequest(new{message = "Error registering Doctor",detail = ex.Message});
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.Email == dto.Email && d.Password == dto.Password);

            if (doctor == null)
            { 
                return BadRequest("Invalid credentials"); 
            }

            var token = _token.GenerateToken(doctor.Id, doctor.Email, "Doctor");

            return Ok(new{Message = "Doctor login successful",
                Token = token,
                DoctorId = doctor.Id
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Doctors.ToListAsync();
            return Ok(list);
        }
    }
}
