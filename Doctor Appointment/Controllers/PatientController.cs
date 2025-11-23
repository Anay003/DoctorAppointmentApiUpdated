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
    public class PatientController : Controller
    {
        private readonly AppDbContext _db;
        private readonly JwtTokenGenerator _token;
        public PatientController(AppDbContext db, JwtTokenGenerator generateToken)
        {
            _db = db;
            _token = generateToken;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Patient patient)
        {
            try
            {
                _db.Patients.Add(patient);
                await _db.SaveChangesAsync();

                var account = new UserAccount
                {
                    Email = patient.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(patient.Password),
                    Role = "Patient"
                };

                _db.UserAccounts.Add(account);
                await _db.SaveChangesAsync();

                return Ok(new { patient, account });
            }
            catch (Exception ex)
            {
                return BadRequest(new{message = "Error registering Patient",detail = ex.Message});
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var patient = await _db.Patients.FirstOrDefaultAsync(
                p => p.Email == dto.Email && p.Password == dto.Password
            );

            if (patient == null)
            { 
                return BadRequest("Invalid credentials"); 
            }

            var token = _token.GenerateToken(patient.Id, patient.Email, "Patient");

            return Ok(new { Message = "Login successful", Token = token, PatientId = patient.Id });
        }

        [HttpGet]
        [Authorize(Roles = "Doctor, Admin")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Patients.ToListAsync();
            return Ok(list);
        }
    }
}
